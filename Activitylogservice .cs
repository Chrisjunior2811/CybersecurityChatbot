using System;
using System.Collections.Generic;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Task 4 — Activity Log Feature.
    /// Records all significant chatbot actions with timestamps.
    /// Stores last 10 actions. Accessible via "show activity log" command.
    /// </summary>
    public class ActivityLogService
    {
        private const int MaxEntries = 10;

        private readonly List<ActivityEntry> _log = new();

        // ─── Public Interface ─────────────────────────────────────────────────────

        /// <summary>
        /// Adds a new entry to the activity log.
        /// Keeps only the most recent MaxEntries entries.
        /// </summary>
        public void Log(string action, string description)
        {
            _log.Add(new ActivityEntry
            {
                Timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Action = action,
                Description = description
            });

            // Keep only last 10
            if (_log.Count > MaxEntries)
                _log.RemoveAt(0);
        }

        /// <summary>Returns a copy of all log entries (newest last).</summary>
        public List<ActivityEntry> GetAll() => new List<ActivityEntry>(_log);

        /// <summary>Returns a formatted summary string for chat display.</summary>
        public string GetSummary()
        {
            if (_log.Count == 0)
                return "No actions recorded yet.";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("📜 Here's a summary of recent actions:\n");
            for (int i = 0; i < _log.Count; i++)
            {
                var e = _log[i];
                sb.AppendLine($"  {i + 1}. [{e.Timestamp}] {e.Action} — {e.Description}");
            }
            return sb.ToString();
        }

        /// <summary>Clears all log entries.</summary>
        public void Clear() => _log.Clear();
    }
}