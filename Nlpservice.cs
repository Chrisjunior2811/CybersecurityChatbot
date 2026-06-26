using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Task 3 — NLP Simulation.
    /// Uses keyword detection and string manipulation (string.Contains, Regex)
    /// to understand user intent even when phrased differently.
    /// Recognises task commands, quiz requests, log requests, and cybersecurity topics.
    /// </summary>
    public class NlpService
    {
        // ─── Intent Enum ──────────────────────────────────────────────────────────

        public enum Intent
        {
            AddTask, ViewTasks, DeleteTask, CompleteTask, SetReminder,
            StartQuiz,
            ShowLog,
            CyberTopic,
            FollowUp,
            Greeting,
            Unknown
        }

        // ─── Intent Keyword Maps ──────────────────────────────────────────────────

        private static readonly Dictionary<Intent, string[]> _intentMap = new()
        {
            [Intent.AddTask] = new[] { "add task", "create task", "new task",
                                            "remind me to", "set a reminder", "add a reminder",
                                            "i need to", "i want to" },
            [Intent.ViewTasks] = new[] { "view tasks", "show tasks", "my tasks",
                                            "list tasks", "what tasks", "show my tasks" },
            [Intent.DeleteTask] = new[] { "delete task", "remove task", "cancel task" },
            [Intent.CompleteTask] = new[] { "complete task", "mark done", "mark complete",
                                            "finished task", "done with task" },
            [Intent.SetReminder] = new[] { "remind me", "set reminder", "reminder for",
                                            "remind me in", "remind me on" },
            [Intent.StartQuiz] = new[] { "start quiz", "play quiz", "take quiz",
                                            "quiz me", "test me", "quiz", "start game",
                                            "test my knowledge" },
            [Intent.ShowLog] = new[] { "show activity log", "activity log",
                                            "what have you done", "show log",
                                            "recent actions", "what did you do" },
            [Intent.Greeting] = new[] { "hello", "hi", "hey", "good morning",
                                            "good afternoon", "howzit", "how are you" },
            [Intent.FollowUp] = new[] { "tell me more", "give me another tip",
                                            "another tip", "explain more", "more details",
                                            "what else", "continue", "go on" }
        };

        private static readonly string[] _cyberTopics = {
            "password", "phishing", "malware", "scam", "privacy",
            "2fa", "two factor", "safe browsing", "public wifi",
            "social engineering", "ransomware", "virus", "antivirus"
        };

        // ─── Public Methods ───────────────────────────────────────────────────────

        /// <summary>
        /// Detects the user's intent from their input using keyword matching.
        /// </summary>
        public Intent DetectIntent(string input)
        {
            string lower = input.ToLower().Trim();

            foreach (var pair in _intentMap)
                foreach (string keyword in pair.Value)
                    if (lower.Contains(keyword))
                        return pair.Key;

            foreach (string topic in _cyberTopics)
                if (lower.Contains(topic))
                    return Intent.CyberTopic;

            return Intent.Unknown;
        }

        /// <summary>
        /// Extracts a task title from natural language input.
        /// e.g. "add a task to enable 2FA" → "Enable 2FA"
        /// </summary>
        public string ExtractTaskTitle(string input)
        {
            string lower = input.ToLower();
            string[] stripPhrases = {
                "add task", "add a task", "create task", "create a task",
                "new task", "remind me to", "i need to", "i want to",
                "set a reminder to", "add a reminder to", "to "
            };

            foreach (string phrase in stripPhrases)
            {
                int idx = lower.IndexOf(phrase);
                if (idx >= 0)
                {
                    string remainder = input.Substring(idx + phrase.Length).Trim();
                    if (remainder.Length > 0)
                    {
                        // Capitalise first letter
                        return char.ToUpper(remainder[0]) + remainder.Substring(1);
                    }
                }
            }

            return input.Trim();
        }

        /// <summary>
        /// Extracts a reminder day count from input like "remind me in 7 days".
        /// Returns null if no number found.
        /// </summary>
        public int? ExtractReminderDays(string input)
        {
            var match = Regex.Match(input, @"(\d+)\s*(day|days|week|weeks)");
            if (match.Success)
            {
                int num = int.Parse(match.Groups[1].Value);
                bool isWeek = match.Groups[2].Value.StartsWith("week");
                return isWeek ? num * 7 : num;
            }
            return null;
        }

        /// <summary>
        /// Detects a cybersecurity topic keyword from the input.
        /// Returns the matched keyword or null.
        /// </summary>
        public string? ExtractTopic(string input)
        {
            string lower = input.ToLower();
            foreach (string topic in _cyberTopics)
                if (lower.Contains(topic)) return topic;
            return null;
        }
    }
}