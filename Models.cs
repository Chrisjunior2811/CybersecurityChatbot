using System;

namespace CybersecurityChatbotGUI
{
    // ═══════════════════════════════════════════════════════════════
    //  CyberTask — represents a cybersecurity task stored in MySQL
    // ═══════════════════════════════════════════════════════════════
    public class CyberTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public DateTime? ReminderDate { get; set; }

        public string ReminderDisplay =>
            ReminderDate.HasValue
                ? ReminderDate.Value.ToString("dd MMM yyyy")
                : "No reminder";
    }

    // ═══════════════════════════════════════════════════════════════
    //  ActivityEntry — one row in the activity log
    // ═══════════════════════════════════════════════════════════════
    public class ActivityEntry
    {
        public string Timestamp { get; set; } = "";
        public string Action { get; set; } = "";
        public string Description { get; set; } = "";
    }
}