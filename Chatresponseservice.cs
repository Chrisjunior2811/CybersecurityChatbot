using System;
using System.Collections.Generic;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Carries forward all Part 1 and Part 2 chatbot logic into the GUI:
    /// keyword responses, random tips, sentiment detection, memory/recall.
    /// </summary>
    public class ChatResponseService
    {
        private readonly Random _random = new();

        // ─── Memory ───────────────────────────────────────────────────────────────
        public string? FavouriteTopic { get; private set; }
        public string? LastTopic { get; private set; }

        // ─── Random Tip Pools (Part 2 Task 3) ────────────────────────────────────
        private readonly Dictionary<string, string[]> _randomPools = new()
        {
            ["phishing"] = new[] {
                "🎣 Always check the sender's email address carefully. Cybercriminals use addresses like 'support@absa-help.net' instead of 'support@absa.co.za'. When in doubt — delete it.",
                "🎣 Be suspicious of emails that create urgency — 'Your account will be closed in 24 hours!' Legitimate companies don't rush you into clicking links.",
                "🎣 Hover over links before clicking — the real URL appears at the bottom of your browser. Use https://www.virustotal.com to scan suspicious links.",
                "🎣 No bank or government department will ever ask for your password, PIN, or OTP via email or SMS. Report phishing emails immediately."
            },
            ["password"] = new[] {
                "🔑 Use a passphrase instead of a single word. Example: 'Coffee!Sunrise#Laptop9'. Aim for at least 12 characters mixing letters, numbers, symbols.",
                "🔑 Never reuse the same password across multiple sites. Use a password manager like Bitwarden or KeePass to manage them safely.",
                "🔑 Change your passwords immediately if you suspect a breach. Check https://haveibeenpwned.com to see if your email was leaked.",
                "🔑 Avoid personal details in passwords — names, birthdays, and ID numbers are the first things attackers try."
            },
            ["scam"] = new[] {
                "⚠️ If something sounds too good to be true — it is. 'You've won R50,000!' is always a scam. Never pay a fee to claim a prize.",
                "⚠️ Fake job offers are common in South Africa. If a recruiter asks for your bank details or ID upfront — stop immediately.",
                "⚠️ Romance scams target people on dating apps. Never send money to someone you have not met in person. Reverse image search their photo.",
                "⚠️ Fake SARS refund SMSes are very common. SARS will never ask you to click a link. Always log in directly at www.sars.gov.za."
            },
            ["privacy"] = new[] {
                "🔏 Review your social media privacy settings regularly. Attackers harvest personal info from public profiles for targeted scams.",
                "🔏 Be careful what personal details you share online — your full name, ID number, and address can be used for identity theft.",
                "🔏 Apps often request more permissions than they need. A flashlight app does not need access to your contacts or location."
            }
        };

        // ─── Keyword Responses (Part 1 + Part 2 Task 2) ──────────────────────────
        private readonly Dictionary<string[], string> _responses;

        public ChatResponseService()
        {
            _responses = new Dictionary<string[], string>(new KeywordComparer())
            {
                { new[]{"how are you","how r u","how do you do"},
                  "I'm doing great, thanks for asking! 😊 I'm your Cybersecurity Awareness Assistant — here to help keep you safe online." },
                { new[]{"what is your purpose","what do you do","what can you do","who are you"},
                  "I'm your Cybersecurity Awareness Assistant! 🛡 I cover phishing, passwords, malware, safe browsing, 2FA, social engineering, and more." },
                { new[]{"help","what can i ask","topics"},
                  "You can ask me about:\n🔑 password  |  🎣 phishing  |  🌐 safe browsing\n🦠 malware  |  🕵 social engineering\n🔒 2fa  |  📡 public wifi  |  ⚠️ scam  |  🔏 privacy" },
                { new[]{"password","passwords","passphrase"},
                  "🔑 PASSWORD SAFETY:\n✅ Use at least 12 characters with uppercase, lowercase, numbers and symbols.\n✅ Never reuse passwords across sites.\n✅ Use a password manager like Bitwarden.\n❌ Avoid names, birthdays, or dictionary words." },
                { new[]{"phishing","phish","scam email","fake email"},
                  "🎣 PHISHING AWARENESS:\nPhishing is a trick where cybercriminals send fake emails pretending to be banks or SARS.\n🚩 Watch for: urgent language, misspelled sender addresses, suspicious links.\n✅ When in doubt — delete it." },
                { new[]{"safe browsing","browsing","suspicious link","website"},
                  "🌐 SAFE BROWSING:\n✅ Look for HTTPS and a padlock 🔒 in the address bar.\n✅ Keep your browser updated.\n✅ Use an ad blocker.\n❌ Don't download files from untrusted websites." },
                { new[]{"malware","virus","ransomware","trojan","spyware"},
                  "🦠 MALWARE:\nMalware is malicious software designed to damage or gain unauthorised access to your device.\nTypes: Virus, Ransomware, Trojan, Spyware.\n✅ Install reputable antivirus and back up your data regularly." },
                { new[]{"social engineering","social","vishing","smishing"},
                  "🕵 SOCIAL ENGINEERING:\nAttackers manipulate people — not systems — to reveal confidential information.\nTypes: Vishing (phone), Smishing (SMS), Pretexting.\n✅ No legitimate company will ask for your PIN or OTP." },
                { new[]{"2fa","two factor","two-factor","mfa"},
                  "🔒 TWO-FACTOR AUTHENTICATION (2FA):\n✅ Enable 2FA on email, banking, and social media accounts.\n✅ Use an authenticator app (Google Authenticator, Authy) rather than SMS OTPs.\n❌ Never share your OTP with anyone." },
                { new[]{"public wifi","wifi","wi-fi","hotspot"},
                  "📡 PUBLIC WI-FI RISKS:\nPublic Wi-Fi is often unsecured — attackers can intercept your data.\n✅ Use a VPN on public Wi-Fi.\n✅ Avoid banking on public Wi-Fi.\n❌ Don't use free USB charging stations — juice jacking is real." },
                { new[]{"scam","fraud","fake","lottery","prize"},
                  "⚠️ SCAM AWARENESS:\nScams come in many forms — fake prizes, job offers, romance scams, fake SARS refunds.\n🚩 If it sounds too good to be true — it is.\n✅ Always verify independently before sharing any details." },
                { new[]{"privacy","personal data","identity theft"},
                  "🔏 PRIVACY:\n✅ Limit what you share on social media.\n✅ Never post photos of your ID, passport, or bank card.\n✅ Review app permissions regularly.\n❌ Never share your ID number or banking details online." },
                { new[]{"about","who made you","who created you"},
                  "I was created as part of a Cybersecurity Awareness campaign to help South African citizens stay safe online. 🛡" }
            };
        }

        // ─── Public Methods ───────────────────────────────────────────────────────

        /// <summary>
        /// Returns a response for the given input, applying:
        /// sentiment detection, memory storage, random tips, keyword matching.
        /// </summary>
        public string GetResponse(string input)
        {
            string lower = input.ToLower().Trim();

            // ── Sentiment prefix ───────────────────────────────────
            string prefix = GetSentimentPrefix(lower);

            // ── Memory: detect interest statement ─────────────────
            string? memAck = DetectInterest(input);
            if (memAck != null)
            {
                string tip = GetRandomTip(lower) ?? GetKeywordResponse(lower);
                LastTopic = FavouriteTopic;
                return prefix + memAck + "\n\nHere's a tip on that:\n" + tip;
            }

            // ── Follow-up ──────────────────────────────────────────
            if (IsFollowUp(lower) && LastTopic != null)
            {
                string followUp = GetRandomTip(LastTopic) ?? GetKeywordResponse(LastTopic);
                return $"Sure! Here's another tip on {LastTopic}:\n\n{followUp}";
            }

            // ── Random tip pool first ──────────────────────────────
            string? random = GetRandomTip(lower);
            if (random != null)
            {
                LastTopic = ExtractTopic(lower);
                string recall = GetRecallHint(lower);
                return prefix + random + recall;
            }

            // ── Keyword response ───────────────────────────────────
            string core = GetKeywordResponse(lower);
            LastTopic = ExtractTopic(lower) ?? lower;
            return prefix + core + GetRecallHint(lower);
        }

        // ─── Private Helpers ──────────────────────────────────────────────────────

        private string GetKeywordResponse(string input)
        {
            foreach (var entry in _responses)
                foreach (string keyword in entry.Key)
                    if (input.Contains(keyword))
                        return entry.Value;

            return "I'm sorry, I didn't quite understand that. Could you rephrase?\nType 'help' to see all available topics.";
        }

        private string? GetRandomTip(string input)
        {
            foreach (var pool in _randomPools)
                if (input.Contains(pool.Key))
                {
                    var tips = pool.Value;
                    return tips[_random.Next(tips.Length)];
                }
            return null;
        }

        private string? DetectInterest(string input)
        {
            string lower = input.ToLower();
            string[] phrases = { "interested in", "i like", "i love",
                                  "want to know about", "curious about",
                                  "worried about", "scared of" };
            foreach (string phrase in phrases)
            {
                int idx = lower.IndexOf(phrase);
                if (idx >= 0)
                {
                    string topic = input.Substring(idx + phrase.Length).Trim(' ', '.', '!', '?');
                    if (topic.Length > 0)
                    {
                        FavouriteTopic = topic.ToLower();
                        LastTopic = FavouriteTopic;
                        return $"Great! I'll remember that you're interested in {topic}. " +
                               "It's a crucial part of staying safe online!";
                    }
                }
            }
            return null;
        }

        private string GetRecallHint(string input)
        {
            if (FavouriteTopic != null &&
                input.Contains(FavouriteTopic, StringComparison.OrdinalIgnoreCase))
                return $"\n\n💡 As someone interested in {FavouriteTopic}, " +
                       "you might also want to review the security settings on your accounts.";
            return "";
        }

        private static bool IsFollowUp(string input)
        {
            string[] phrases = { "give me another tip", "another tip", "tell me more",
                                  "explain more", "more details", "what else", "continue" };
            foreach (string p in phrases)
                if (input.Contains(p)) return true;
            return false;
        }

        private static string GetSentimentPrefix(string input)
        {
            string[] worried = { "worried", "scared", "afraid", "anxious", "fear", "concerned" };
            string[] curious = { "curious", "wondering", "want to know" };
            string[] frustrated = { "frustrated", "confused", "don't understand",
                                    "dont understand", "difficult", "hard" };

            foreach (string w in worried)
                if (input.Contains(w))
                    return "It's completely understandable to feel that way. Scammers can be very convincing. Let me help you stay safe. 🛡\n\n";
            foreach (string w in frustrated)
                if (input.Contains(w))
                    return "Don't worry — cybersecurity can feel overwhelming at first, but I'll break it down simply. 💪\n\n";
            foreach (string w in curious)
                if (input.Contains(w))
                    return "Great question! I love the curiosity — learning about cybersecurity is one of the best ways to stay protected. 😊\n\n";

            return "";
        }

        private static string? ExtractTopic(string input)
        {
            string[] topics = { "password", "phishing", "malware", "scam", "privacy",
                                 "2fa", "safe browsing", "public wifi", "social" };
            foreach (string t in topics)
                if (input.Contains(t)) return t;
            return null;
        }
    }

    // ─── KeywordComparer helper ───────────────────────────────────────────────────
    internal class KeywordComparer : IEqualityComparer<string[]>
    {
        public bool Equals(string[]? x, string[]? y) => ReferenceEquals(x, y);
        public int GetHashCode(string[] obj) => obj.GetHashCode();
    }
}