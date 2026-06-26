using System;
using System.Collections.Generic;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Task 2 — Cybersecurity Mini-Game (Quiz).
    /// Holds 12+ questions with multiple-choice and true/false formats.
    /// Tracks score and provides feedback per answer and at end of quiz.
    /// </summary>
    public class QuizService
    {
        // ─── Question Model ───────────────────────────────────────────────────────

        public class Question
        {
            public string Text { get; set; } = "";
            public List<string> Options { get; set; } = new();
            public int CorrectIndex { get; set; }
            public string Explanation { get; set; } = "";
            public bool IsTrueFalse { get; set; }
        }

        // ─── Question Bank (12 questions) ─────────────────────────────────────────

        private readonly List<Question> _questions = new()
        {
            new Question {
                Text = "What should you do if you receive an email asking for your password?",
                Options = new() { "Reply with your password", "Delete the email",
                                  "Report the email as phishing", "Ignore it" },
                CorrectIndex = 2,
                Explanation = "✅ Correct! Reporting phishing emails helps prevent scams. " +
                              "No legitimate company will ever ask for your password via email."
            },
            new Question {
                Text = "True or False: Using the same password for multiple accounts is safe.",
                Options = new() { "True", "False" },
                CorrectIndex = 1,
                IsTrueFalse = true,
                Explanation = "✅ False! If one account is breached, attackers try that password everywhere. " +
                              "Use a unique password for every account."
            },
            new Question {
                Text = "What does '2FA' stand for?",
                Options = new() { "Two-Factor Authentication", "Two-File Access",
                                  "Twice-Fast Algorithm", "Two-Form Application" },
                CorrectIndex = 0,
                Explanation = "✅ Correct! Two-Factor Authentication adds a second layer of security " +
                              "beyond your password."
            },
            new Question {
                Text = "Which of these is the strongest password?",
                Options = new() { "password123", "John1990", "T$7mK!wQ2#rP", "qwerty" },
                CorrectIndex = 2,
                Explanation = "✅ Correct! A strong password uses uppercase, lowercase, numbers " +
                              "and symbols with at least 12 characters."
            },
            new Question {
                Text = "True or False: Public Wi-Fi is safe to use for online banking.",
                Options = new() { "True", "False" },
                CorrectIndex = 1,
                IsTrueFalse = true,
                Explanation = "✅ False! Public Wi-Fi is often unsecured. Use a VPN or wait " +
                              "until you are on a trusted network for banking."
            },
            new Question {
                Text = "What is 'phishing'?",
                Options = new() { "A type of malware that encrypts files",
                                  "A fake message designed to steal your information",
                                  "A method to speed up your internet",
                                  "A way to recover lost passwords" },
                CorrectIndex = 1,
                Explanation = "✅ Correct! Phishing tricks you into revealing sensitive information " +
                              "by pretending to be a trusted source."
            },
            new Question {
                Text = "Which of these is a sign of a phishing email?",
                Options = new() { "It comes from your bank's official domain",
                                  "It has urgent language like 'Act now or lose access!'",
                                  "It has your full name in the greeting",
                                  "It does not contain any links" },
                CorrectIndex = 1,
                Explanation = "✅ Correct! Urgency is a classic phishing tactic to make you act " +
                              "without thinking carefully."
            },
            new Question {
                Text = "True or False: Antivirus software can protect against all cyber threats.",
                Options = new() { "True", "False" },
                CorrectIndex = 1,
                IsTrueFalse = true,
                Explanation = "✅ False! Antivirus helps but cannot catch every threat. " +
                              "Good habits like not clicking suspicious links are equally important."
            },
            new Question {
                Text = "What should you do before clicking a link in an email?",
                Options = new() { "Click it immediately if it looks official",
                                  "Hover over it to see the real URL",
                                  "Forward it to friends first",
                                  "Reply to the sender to confirm" },
                CorrectIndex = 1,
                Explanation = "✅ Correct! Hovering reveals the real URL. " +
                              "If it looks suspicious or doesn't match the sender's domain — don't click."
            },
            new Question {
                Text = "What is ransomware?",
                Options = new() { "Software that speeds up your computer",
                                  "Malware that locks your files and demands payment",
                                  "A type of firewall",
                                  "A secure messaging app" },
                CorrectIndex = 1,
                Explanation = "✅ Correct! Ransomware encrypts your files and demands a ransom. " +
                              "Regular backups are the best defence."
            },
            new Question {
                Text = "True or False: You should share your OTP with your bank if they call you.",
                Options = new() { "True", "False" },
                CorrectIndex = 1,
                IsTrueFalse = true,
                Explanation = "✅ False! No legitimate bank will ever ask for your OTP over the phone. " +
                              "This is a vishing (voice phishing) scam."
            },
            new Question {
                Text = "Which action best protects your social media account?",
                Options = new() { "Use a simple password you can remember easily",
                                  "Share your login with trusted friends only",
                                  "Enable two-factor authentication",
                                  "Log in from public computers" },
                CorrectIndex = 2,
                Explanation = "✅ Correct! Two-factor authentication significantly reduces " +
                              "the risk of unauthorised access even if your password is stolen."
            }
        };

        // ─── State ────────────────────────────────────────────────────────────────

        private List<Question> _shuffled = new();
        private int _current = 0;
        private int _score = 0;

        public int TotalQuestions => _shuffled.Count;
        public int CurrentIndex => _current;
        public int Score => _score;
        public bool IsFinished => _current >= _shuffled.Count;

        // ─── Public Methods ───────────────────────────────────────────────────────

        /// <summary>Resets and shuffles questions for a new game.</summary>
        public void Start()
        {
            _shuffled = new List<Question>(_questions);
            // Fisher-Yates shuffle
            var rng = new Random();
            for (int i = _shuffled.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (_shuffled[i], _shuffled[j]) = (_shuffled[j], _shuffled[i]);
            }
            _current = 0;
            _score = 0;
        }

        /// <summary>Returns the current question.</summary>
        public Question? GetCurrentQuestion()
        {
            if (_current < _shuffled.Count) return _shuffled[_current];
            return null;
        }

        /// <summary>Submits an answer. Returns the explanation text.</summary>
        public (bool correct, string feedback) SubmitAnswer(int selectedIndex)
        {
            var q = _shuffled[_current];
            bool correct = selectedIndex == q.CorrectIndex;
            if (correct) _score++;
            _current++;

            string feedback = correct
                ? q.Explanation
                : $"❌ Incorrect. The correct answer was: \"{q.Options[q.CorrectIndex]}\"\n\n{q.Explanation}";

            return (correct, feedback);
        }

        /// <summary>Returns final score message based on performance.</summary>
        public string GetFinalFeedback()
        {
            double pct = (double)_score / _shuffled.Count * 100;
            return pct >= 80
                ? "🎉 Great job! You're a cybersecurity pro! Keep it up!"
                : pct >= 50
                    ? "👍 Good effort! Review the topics you missed to stay safer online."
                    : "📚 Keep learning to stay safe online! Try again to improve your score.";
        }
    }
}