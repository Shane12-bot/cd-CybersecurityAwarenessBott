
using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityAwarenessBot.GUI.Services
{
    public class ChatbotService
    {
        private readonly Dictionary<string, List<string>> responses =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["password"] = new()
                {
                    "Use a long, unique password for every account. A password manager can help.",
                    "Enable multi-factor authentication, especially for email and banking accounts.",
                    "Avoid using personal details such as your birthday or name in passwords."
                },
                ["phishing"] = new()
                {
                    "Check the sender's email address carefully. Scammers often imitate trusted organisations.",
                    "Be cautious of messages that pressure you to act urgently or reveal personal information.",
                    "Never open unexpected attachments or suspicious links. Verify messages through official channels."
                },
                ["scam"] = new()
                {
                    "Be suspicious of offers promising guaranteed rewards or demanding urgent payments.",
                    "Never share your banking PIN, password or one-time password with strangers.",
                    "Verify unexpected requests for money using a trusted contact number."
                },
                ["privacy"] = new()
                {
                    "Review your social media privacy settings and limit who can see your information.",
                    "Only share personal information online when necessary.",
                    "Keep your devices updated and enable multi-factor authentication."
                },
                ["safe browsing"] = new()
                {
                    "Check that websites use HTTPS before entering sensitive information.",
                    "Avoid downloading files from websites you do not trust.",
                    "Keep your browser updated and avoid unfamiliar links."
                }
            };

        private string userName = "";
        private string favouriteTopic = "";
        private string currentTopic = "";

        private readonly Random random = new();

        public string GetCommandIntent(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return "none";

            string input = message.ToLowerInvariant();

            if (ContainsAny(input,
                "activity log", "show activity", "show activities",
                "my activities", "recent activities", "view activities",
                "what have you done for me", "show my history",
                "view my history", "what did you do",
                "check my activity", "previous activities",
                "display activity"))
                return "activity";

            if (ContainsAny(input,
                "start quiz", "quiz", "test my knowledge",
                "test me", "challenge me", "take a test",
                "start a test", "ask me questions",
                "cybersecurity questions", "check my knowledge",
                "play quiz"))
                return "quiz";

            if (ContainsAny(input,
                "task assistant", "open tasks", "manage tasks",
                "my tasks", "show tasks", "add task",
                "to-do", "todo", "reminder", "remind me",
                "remember to", "schedule a task",
                "create a task", "new task", "delete task",
                "complete task", "mark task"))
                return "task";

            return "none";
        }

        public string GetResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return "Please enter a message so I can help you.";

            string input = message.Trim();
            string normalised = input.TrimEnd('.', '!', '?', ' ');

            string intent = GetCommandIntent(input);

            if (intent == "activity")
                return "You can view your recent interactions, tasks and quiz activities in the Activity Log.";

            if (intent == "quiz")
                return "Let's test your cybersecurity knowledge! Open Start Quiz to begin.";

            if (intent == "task")
                return "Open the Task Assistant to add, view, complete and delete cybersecurity tasks or reminders.";

            if (input.StartsWith("my name is ",
                StringComparison.OrdinalIgnoreCase))
            {
                string name = input.Substring(11)
                    .Trim().TrimEnd('.', '!', '?');

                if (name.Length > 0)
                {
                    userName = name;
                    return $"Nice to meet you, {userName}! I'll remember your name during this conversation.";
                }
            }

            string topic = ExtractFavouriteTopic(input);

            if (!string.IsNullOrWhiteSpace(topic))
            {
                favouriteTopic = topic;
                currentTopic = FindTopic(topic);

                return $"Great! I'll remember that you're interested in {favouriteTopic}.";
            }

            if (ContainsAny(normalised,
                "what is my name", "what's my name",
                "whats my name", "who am i",
                "do you remember my name"))
            {
                return string.IsNullOrWhiteSpace(userName)
                    ? "You haven't told me your name yet. Try saying: My name is Shane."
                    : $"Your name is {userName}.";
            }

            if (ContainsAny(normalised,
                "what am i interested in",
                "what is my favourite topic",
                "what is my favorite topic",
                "what's my favourite topic",
                "what's my favorite topic"))
            {
                return string.IsNullOrWhiteSpace(favouriteTopic)
                    ? "You haven't told me your favourite topic yet."
                    : $"You're interested in {favouriteTopic}.";
            }

            if (ContainsAny(input, "worried", "scared", "afraid",
                "anxious", "concerned"))
                return GetSentimentResponse("worried");

            if (ContainsAny(input, "curious", "interested",
                "want to learn", "keen to learn"))
                return GetSentimentResponse("curious");

            if (ContainsAny(input, "frustrated", "confused",
                "annoyed", "overwhelmed"))
                return GetSentimentResponse("frustrated");

            if (ContainsAny(input, "another tip", "tell me more",
                "explain more", "more information", "another one",
                "more tips", "go on"))
            {
                if (responses.ContainsKey(currentTopic))
                    return GetPersonalisedResponse(currentTopic);

                return "Ask me about passwords, phishing, scams, privacy or safe browsing first.";
            }

            if (ContainsAny(input, "how are you"))
                return "I'm running well and ready to help you stay safe online!";

            if (ContainsAny(input, "your purpose", "what is your purpose"))
                return "I'm here to help you recognise cyber threats and practise safer online habits.";

            if (ContainsAny(input, "what can i ask",
                "what can you help me with"))
                return "You can ask about passwords, phishing, scams, privacy, safe browsing, tasks, reminders and cybersecurity quizzes.";

            if (normalised.Equals("hello",
                StringComparison.OrdinalIgnoreCase) ||
                normalised.Equals("hi",
                StringComparison.OrdinalIgnoreCase) ||
                normalised.Equals("hey",
                StringComparison.OrdinalIgnoreCase))
            {
                return string.IsNullOrWhiteSpace(userName)
                    ? "Hello! How can I help you stay safe online today?"
                    : $"Hello, {userName}! How can I help you stay safe online today?";
            }

            if (normalised.Equals("bye",
                StringComparison.OrdinalIgnoreCase) ||
                normalised.Equals("goodbye",
                StringComparison.OrdinalIgnoreCase))
            {
                return "Goodbye! Stay safe online and remember to think before you click.";
            }

            List<string> matchedTopics = FindAllTopics(input);

            if (matchedTopics.Count > 1)
            {
                string result = "I noticed several cybersecurity topics in your message:" +
                                Environment.NewLine;

                foreach (string matchedTopic in matchedTopics)
                {
                    result += Environment.NewLine +
                              matchedTopic.ToUpperInvariant() + ": " +
                              GetRandomResponse(matchedTopic);
                }

                currentTopic = matchedTopics.Last();
                return result;
            }

            if (matchedTopics.Count == 1)
            {
                currentTopic = matchedTopics[0];
                return GetPersonalisedResponse(currentTopic);
            }

            return "I'm not sure I understand. Try asking about passwords, phishing, scams, privacy or safe browsing. You can also start a quiz, manage tasks or view your activity log.";
        }

        private string ExtractFavouriteTopic(string input)
        {
            string[] prefixes =
            {
                "i'm interested in ",
                "i am interested in ",
                "my favourite topic is ",
                "my favorite topic is ",
                "my favourite subject is ",
                "my favorite subject is ",
                "i like learning about ",
                "i enjoy learning about ",
                "i am curious about ",
                "i'm curious about ",
                "i want to learn about ",
                "i love learning about ",
                "my interest is "
            };

            foreach (string prefix in prefixes)
            {
                if (input.StartsWith(prefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return input.Substring(prefix.Length)
                        .Trim()
                        .TrimEnd('.', '!', '?');
                }
            }

            return "";
        }

        private string GetRandomResponse(string topic)
        {
            if (!responses.TryGetValue(topic,
                out List<string>? options) ||
                options == null || options.Count == 0)
            {
                return "I don't have information about that topic yet.";
            }

            return options[random.Next(options.Count)];
        }

        private string GetPersonalisedResponse(string topic)
        {
            string response = GetRandomResponse(topic);

            return string.IsNullOrWhiteSpace(userName)
                ? response
                : $"{userName}, {response}";
        }

        private bool ContainsAny(string input, params string[] phrases)
        {
            return phrases.Any(phrase =>
                input.Contains(phrase,
                    StringComparison.OrdinalIgnoreCase));
        }

        private string GetSentimentResponse(string sentiment)
        {
            string topic = currentTopic;

            if (!responses.ContainsKey(topic))
                topic = FindTopic(favouriteTopic);

            string tip = responses.ContainsKey(topic)
                ? GetRandomResponse(topic)
                : "Use unique passwords and enable multi-factor authentication on important accounts.";

            return sentiment switch
            {
                "worried" =>
                    "It's understandable to feel worried about cybersecurity. You're doing the right thing by learning. Here's a tip: " + tip,

                "curious" =>
                    "It's great that you're curious about cybersecurity! Here's something useful: " + tip,

                "frustrated" =>
                    "Cybersecurity can feel confusing, but we can take it one step at a time. Here's a practical tip: " + tip,

                _ => tip
            };
        }

        private string FindTopic(string topic)
        {
            if (string.IsNullOrWhiteSpace(topic))
                return "";

            if (topic.Contains("password",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("passcode",
                StringComparison.OrdinalIgnoreCase))
                return "password";

            if (topic.Contains("phishing",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("fake email",
                StringComparison.OrdinalIgnoreCase))
                return "phishing";

            if (topic.Contains("scam",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("fraud",
                StringComparison.OrdinalIgnoreCase))
                return "scam";

            if (topic.Contains("privacy",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("personal information",
                StringComparison.OrdinalIgnoreCase))
                return "privacy";

            if (topic.Contains("browser",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("browsing",
                StringComparison.OrdinalIgnoreCase) ||
                topic.Contains("internet safety",
                StringComparison.OrdinalIgnoreCase))
                return "safe browsing";

            return "";
        }

        private List<string> FindAllTopics(string input)
        {
            List<string> matchedTopics = new();

            Dictionary<string, string[]> topicKeywords = new()
            {
                ["password"] = new[]
                {
                    "password", "passcode", "login details",
                    "account security", "strong password",
                    "weak password", "password safety"
                },

                ["phishing"] = new[]
                {
                    "phishing", "fake email", "fake emails",
                    "suspicious email", "suspicious emails",
                    "fake message", "suspicious message",
                    "malicious link", "fake website"
                },

                ["scam"] = new[]
                {
                    "scam", "scams", "fraud", "fraudulent",
                    "online fraud", "fake offer", "fake offers",
                    "money scam", "identity theft"
                },

                ["privacy"] = new[]
                {
                    "privacy", "personal information",
                    "private information", "data protection",
                    "data privacy", "social media privacy"
                },

                ["safe browsing"] = new[]
                {
                    "safe browsing", "browsing safety",
                    "internet safety", "web safety",
                    "unsafe website", "website security",
                    "browser security"
                }
            };

            foreach (var topic in topicKeywords)
            {
                if (topic.Value.Any(keyword =>
                    input.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    matchedTopics.Add(topic.Key);
                }
            }

            return matchedTopics;
        }
    }
}

