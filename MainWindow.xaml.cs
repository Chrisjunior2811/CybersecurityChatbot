using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Code-behind for the main WPF window.
    /// Wires together all Part 3 services: Chat, Tasks, Quiz, Activity Log.
    /// </summary>
    public partial class MainWindow : Window
    {
        // ── Services ──────────────────────────────────────────────────────────────
        private readonly ChatResponseService _chatService;
        private readonly QuizService _quizService;
        private readonly DatabaseService _dbService;
        private readonly ActivityLogService _logService;
        private readonly NlpService _nlpService;

        // ── Data bound to ListViews ───────────────────────────────────────────────
        private readonly ObservableCollection<CyberTask> _taskList;
        private readonly ObservableCollection<ActivityEntry> _logList;

        // ── App state ─────────────────────────────────────────────────────────────
        private string _userName = "User";
        private bool _dbAvailable = false;

        // ════════════════════════════════════════════════════════════════════════
        //  Constructor
        // ════════════════════════════════════════════════════════════════════════

        public MainWindow()
        {
            InitializeComponent();

            // Initialise services
            _chatService = new ChatResponseService();
            _quizService = new QuizService();
            _dbService = new DatabaseService();
            _logService = new ActivityLogService();
            _nlpService = new NlpService();

            // Initialise collections
            _taskList = new ObservableCollection<CyberTask>();
            _logList = new ObservableCollection<ActivityEntry>();

            // Bind collections to UI
            TaskListView.ItemsSource = _taskList;
            ActivityLogView.ItemsSource = _logList;

            // Ask for name then initialise DB
            PromptForName();
            InitialiseDatabase();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  Startup helpers
        // ════════════════════════════════════════════════════════════════════════

        private void PromptForName()
        {
            var dialog = new NameDialog { Owner = this };

            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.UserName))
                _userName = dialog.UserName.Trim();

            HeaderUserName.Text = _userName;

            AppendBotMessage(
                $"👋 Welcome, {_userName}! I'm your Cybersecurity Awareness Assistant.\n\n" +
                "Use the tabs above to:\n" +
                "  💬  Chat — ask me about cybersecurity topics\n" +
                "  📋  Tasks — manage your cybersecurity to-do list\n" +
                "  🎮  Quiz — test your cybersecurity knowledge\n" +
                "  📜  Activity Log — see what actions have been taken\n\n" +
                "Type 'help' to see all chat topics.");

            _logService.Log("Session Started", $"User '{_userName}' started a new session");
            RefreshLogView();
        }

        private void InitialiseDatabase()
        {
            try
            {
                _dbService.Initialise();
                _dbAvailable = _dbService.IsAvailable();

                if (_dbAvailable)
                {
                    LoadTasksFromDatabase();
                    UpdateStatusBar("MySQL connected ✅  — tasks are saved to the database");
                }
                else
                {
                    UpdateStatusBar("No database — tasks stored in memory only");
                }
            }
            catch
            {
                _dbAvailable = false;
                UpdateStatusBar("No database — tasks stored in memory only");
            }
        }

        // ════════════════════════════════════════════════════════════════════════
        //  TAB 1 — CHAT
        // ════════════════════════════════════════════════════════════════════════

        // ── Event handlers ────────────────────────────────────────────────────────

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessChatInput();
        }

        private void ChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessChatInput();
        }

        private void QuickTopic_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string topic)
            {
                ChatInput.Text = topic;
                ProcessChatInput();
            }
        }

        // ── Core chat logic ───────────────────────────────────────────────────────

        private void ProcessChatInput()
        {
            string input = ChatInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            AppendUserMessage(input);
            ChatInput.Clear();

            string response = BuildResponse(input);
            AppendBotMessage(response);

            RefreshLogView();
            UpdateStatusBar($"Last message at {DateTime.Now:HH:mm:ss}");
        }

        private string BuildResponse(string input)
        {
            NlpService.Intent intent = _nlpService.DetectIntent(input);

            switch (intent)
            {
                case NlpService.Intent.AddTask:
                    return HandleAddTaskFromChat(input);

                case NlpService.Intent.ViewTasks:
                    MainTabs.SelectedIndex = 1;
                    _logService.Log("View Tasks", "Switched to Tasks tab via chat");
                    return $"Opening your Tasks tab, {_userName}! You have {_taskList.Count} task(s).";

                case NlpService.Intent.StartQuiz:
                    MainTabs.SelectedIndex = 2;
                    _logService.Log("Quiz", "Switched to Quiz tab via chat");
                    return "Opening the Quiz tab! Good luck 🎮";

                case NlpService.Intent.ShowLog:
                    MainTabs.SelectedIndex = 3;
                    return _logService.GetSummary();

                case NlpService.Intent.Greeting:
                    return $"Hey {_userName}! 😊 How can I help you stay safe online today?";

                default:
                    string topic = _nlpService.ExtractTopic(input) ?? input.Substring(0, Math.Min(30, input.Length));
                    _logService.Log("Chat", $"Topic: {topic}");
                    return _chatService.GetResponse(input);
            }
        }

        private string HandleAddTaskFromChat(string input)
        {
            string title = _nlpService.ExtractTaskTitle(input);
            int? days = _nlpService.ExtractReminderDays(input);
            DateTime? date = days.HasValue ? DateTime.Now.AddDays(days.Value) : null;

            var task = new CyberTask
            {
                Title = title,
                Description = $"Added via chat: \"{input}\"",
                Status = "Pending",
                ReminderDate = date
            };

            _taskList.Add(task);
            if (_dbAvailable) _dbService.AddTask(task);

            _logService.Log("Task Added", $"'{title}'" + (days.HasValue ? $" — reminder in {days} day(s)" : ""));

            string reminderNote = days.HasValue
                ? $"I'll remind you in {days} day(s) ({date:dd MMM yyyy})."
                : "No reminder set.";

            return $"✅ Task added: '{title}'\n{reminderNote}\n\nHead to the Tasks tab to manage it.";
        }

        // ── Chat UI helpers ───────────────────────────────────────────────────────

        private void AppendUserMessage(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x16, 0x21, 0x3E)),
                CornerRadius = new CornerRadius(8, 8, 2, 8),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(80, 4, 4, 4),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            border.Child = new TextBlock
            {
                Text = $"👤 {_userName}: {text}",
                Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xF5, 0xA0)),
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };
            ChatMessages.Children.Add(border);
            ChatScroll.ScrollToBottom();
        }

        private void AppendBotMessage(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x2E)),
                CornerRadius = new CornerRadius(8, 8, 8, 2),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(4, 4, 80, 4),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            border.Child = new TextBlock
            {
                Text = $"🤖 Bot: {text}",
                Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xB4, 0xD8)),
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };
            ChatMessages.Children.Add(border);
            ChatScroll.ScrollToBottom();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  TAB 2 — TASKS
        // ════════════════════════════════════════════════════════════════════════

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = TaskTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                ShowTaskMessage("⚠ Title is required.", isError: true);
                return;
            }

            DateTime? reminderDate = null;
            if (int.TryParse(TaskReminder.Text.Trim(), out int days) && days > 0)
                reminderDate = DateTime.Now.AddDays(days);

            var task = new CyberTask
            {
                Title = title,
                Description = TaskDescription.Text.Trim(),
                Status = "Pending",
                ReminderDate = reminderDate
            };

            _taskList.Add(task);
            if (_dbAvailable) _dbService.AddTask(task);

            string reminderNote = reminderDate.HasValue
                ? $" — reminder on {reminderDate.Value:dd MMM yyyy}"
                : "";

            _logService.Log("Task Added", $"'{title}'{reminderNote}");
            RefreshLogView();

            // Clear fields
            TaskTitle.Clear();
            TaskDescription.Clear();
            TaskReminder.Clear();

            ShowTaskMessage($"✅ Task '{title}' added successfully!{reminderNote}", isError: false);
        }

        private void MarkComplete_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListView.SelectedItem is not CyberTask task)
            {
                ShowTaskMessage("⚠ Please select a task from the list first.", isError: true);
                return;
            }

            task.Status = "Completed";
            if (_dbAvailable) _dbService.MarkComplete(task.Id);

            TaskListView.Items.Refresh();
            _logService.Log("Task Completed", $"'{task.Title}'");
            RefreshLogView();
            ShowTaskMessage($"✅ '{task.Title}' marked as completed.", isError: false);
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListView.SelectedItem is not CyberTask task)
            {
                ShowTaskMessage("⚠ Please select a task from the list first.", isError: true);
                return;
            }

            _taskList.Remove(task);
            if (_dbAvailable) _dbService.DeleteTask(task.Id);

            _logService.Log("Task Deleted", $"'{task.Title}'");
            RefreshLogView();
            ShowTaskMessage($"🗑 '{task.Title}' deleted.", isError: false);
        }

        private void TaskListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TaskStatusMsg.Text = "";
        }

        private void LoadTasksFromDatabase()
        {
            _taskList.Clear();
            foreach (CyberTask task in _dbService.GetAllTasks())
                _taskList.Add(task);
        }

        private void ShowTaskMessage(string message, bool isError)
        {
            TaskStatusMsg.Text = message;
            TaskStatusMsg.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(0xE9, 0x45, 0x60))
                : new SolidColorBrush(Color.FromRgb(0x00, 0xF5, 0xA0));
        }

        // ════════════════════════════════════════════════════════════════════════
        //  TAB 3 — QUIZ
        // ════════════════════════════════════════════════════════════════════════

        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            _quizService.Start();
            _logService.Log("Quiz Started", $"{_quizService.TotalQuestions} questions loaded");
            RefreshLogView();

            QuizStartPanel.Visibility = Visibility.Collapsed;
            QuizResultPanel.Visibility = Visibility.Collapsed;
            QuizActivePanel.Visibility = Visibility.Visible;

            RenderCurrentQuestion();
        }

        private void RenderCurrentQuestion()
        {
            QuizService.Question? q = _quizService.GetCurrentQuestion();
            if (q == null) { ShowQuizResults(); return; }

            // Update header info
            QuestionNumber.Text = $"Question {_quizService.CurrentIndex + 1} of {_quizService.TotalQuestions}";
            QuestionText.Text = q.Text;
            FeedbackText.Text = "";
            ScoreDisplay.Text = $"{_quizService.Score} / {_quizService.CurrentIndex}";

            // Progress bar
            QuizProgress.Value = (double)_quizService.CurrentIndex / _quizService.TotalQuestions * 100;

            // Hide next button until answer selected
            NextQuestionBtn.Visibility = Visibility.Collapsed;

            // Build answer option buttons
            AnswerPanel.Children.Clear();
            for (int i = 0; i < q.Options.Count; i++)
            {
                int capturedIndex = i;
                var btn = new Button
                {
                    Content = $"{(char)('A' + i)})  {q.Options[i]}",
                    Style = (Style)FindResource("CyberButton"),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 4, 0, 4),
                    Padding = new Thickness(12, 8, 12, 8)
                };
                btn.Click += (s, e) => OnAnswerSelected(capturedIndex);
                AnswerPanel.Children.Add(btn);
            }
        }

        private void OnAnswerSelected(int selectedIndex)
        {
            // Disable all buttons so user cannot change answer
            foreach (UIElement child in AnswerPanel.Children)
                if (child is Button btn) btn.IsEnabled = false;

            var (correct, feedback) = _quizService.SubmitAnswer(selectedIndex);

            FeedbackText.Text = feedback;
            FeedbackText.Foreground = correct
                ? new SolidColorBrush(Color.FromRgb(0x00, 0xF5, 0xA0))
                : new SolidColorBrush(Color.FromRgb(0xE9, 0x45, 0x60));

            ScoreDisplay.Text = $"{_quizService.Score} / {_quizService.CurrentIndex}";
            NextQuestionBtn.Visibility = Visibility.Visible;
        }

        private void NextQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (_quizService.IsFinished)
                ShowQuizResults();
            else
                RenderCurrentQuestion();
        }

        private void ShowQuizResults()
        {
            QuizActivePanel.Visibility = Visibility.Collapsed;
            QuizResultPanel.Visibility = Visibility.Visible;
            QuizProgress.Value = 100;

            FinalScoreText.Text = $"{_quizService.Score} / {_quizService.TotalQuestions}";
            FinalFeedbackText.Text = _quizService.GetFinalFeedback();
            ScoreDisplay.Text = $"{_quizService.Score} / {_quizService.TotalQuestions}";

            _logService.Log("Quiz Completed",
                $"Score: {_quizService.Score}/{_quizService.TotalQuestions}");
            RefreshLogView();
        }

        // ════════════════════════════════════════════════════════════════════════
        //  TAB 4 — ACTIVITY LOG
        // ════════════════════════════════════════════════════════════════════════

        private void ClearLog_Click(object sender, RoutedEventArgs e)
        {
            _logService.Clear();
            _logList.Clear();
        }

        private void RefreshLogView()
        {
            _logList.Clear();
            foreach (ActivityEntry entry in _logService.GetAll())
                _logList.Add(entry);
        }

        // ════════════════════════════════════════════════════════════════════════
        //  Utility
        // ════════════════════════════════════════════════════════════════════════

        private void UpdateStatusBar(string message)
        {
            StatusBar.Text = message;
        }
    }
}