
using System;
using System.Drawing;
using System.Windows.Forms;
using CybersecurityAwarenessBot.GUI.Services;

namespace CybersecurityAwarenessBot.GUI
{
    public partial class frmCybersecurityBot : Form
    {
        private readonly ChatbotService chatbotService = new();
        private readonly AudioService audioService = new();
        private readonly ActivityLogService activityLogService = new();
        private readonly ConversationHistoryService conversationHistoryService = new();

        private RichTextBox rtbChatHistory = null!;
        private TextBox txtUserInput = null!;
        private Button btnSend = null!;
        private Button button1 = null!;

        public frmCybersecurityBot()
        {
            InitializeComponent();
            BuildInterface();

            Load += frmCybersecurityBot_Load;
        }

        private void BuildInterface()
        {
            Text = "Cybersecurity Awareness Bot";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(800, 550);

            rtbChatHistory = new RichTextBox
            {
                Name = "rtbChatHistory",
                Location = new Point(20, 65),
                Size = new Size(940, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                BackColor = Color.White
            };

            txtUserInput = new TextBox
            {
                Name = "txtUserInput",
                Location = new Point(20, 565),
                Size = new Size(700, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                         AnchorStyles.Right
            };

            btnSend = new Button
            {
                Name = "btnSend",
                Text = "Send",
                Location = new Point(735, 563),
                Size = new Size(100, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            button1 = new Button
            {
                Name = "button1",
                Text = "Reset",
                Location = new Point(845, 563),
                Size = new Size(115, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            btnSend.Click += btnSend_Click;
            button1.Click += button1_Click;
            txtUserInput.KeyDown += txtUserInput_KeyDown;

            Controls.Add(rtbChatHistory);
            Controls.Add(txtUserInput);
            Controls.Add(btnSend);
            Controls.Add(button1);

            AddFeatureButton("Activity Log", 20, btnActivityLog_Click);
            AddFeatureButton("Start Quiz", 155, btnOpenQuiz_Click);
            AddFeatureButton("Task Assistant", 290, btnOpenTasks_Click);
            AddFeatureButton("View History", 425, btnViewHistory_Click);
            AddFeatureButton("Clear History", 560, btnClearHistory_Click);
        }

        private void AddFeatureButton(string text, int x, EventHandler click)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 12),
                Size = new Size(125, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            button.Click += click;
            Controls.Add(button);
        }

        private void frmCybersecurityBot_Load(object? sender, EventArgs e)
        {
            ShowWelcomeMessage();

            try
            {
                LoadConversationHistory();
                activityLogService.LogActivity("Cybersecurity chatbot started.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database history could not be loaded.\n\n" + ex.Message,
                    "Database Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            audioService.PlayWelcomeGreeting();
            txtUserInput.Focus();
        }

        private void ShowWelcomeMessage()
        {
            rtbChatHistory.Clear();

            rtbChatHistory.AppendText(
                "==================================================\n" +
                "        CYBERSECURITY AWARENESS BOT\n" +
                "==================================================\n\n" +
                "              /\\\n" +
                "             /  \\\n" +
                "            /____\\\n" +
                "            |    |\n" +
                "            |____|\n\n" +
                "Bot: Welcome to the Cybersecurity Awareness Bot!\n" +
                "Bot: I can help you learn about:\n" +
                "     • Password safety\n" +
                "     • Phishing\n" +
                "     • Online scams\n" +
                "     • Privacy\n" +
                "     • Safe browsing\n\n" +
                "Bot: Tell me your name or favourite topic.\n" +
                "Bot: Try 'My name is Alex'.\n" +
                "Bot: Ask 'Tell me more' or 'Give me another tip'.\n\n" +
                "Bot: Use the buttons above to access the other features.\n\n");

            rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
            rtbChatHistory.ScrollToCaret();
        }

        private void LoadConversationHistory()
        {
            var history = conversationHistoryService.GetConversationHistory(50);

            if (history.Count == 0)
                return;

            rtbChatHistory.AppendText(
                "\n--------------- PREVIOUS CONVERSATION ---------------\n");

            foreach (var entry in history)
            {
                rtbChatHistory.AppendText(
                    entry.Timestamp.ToString("dd/MM/yyyy HH:mm:ss") +
                    " | " + entry.Sender + ": " +
                    entry.Message + Environment.NewLine);
            }

            rtbChatHistory.AppendText(
                "------------------------------------------------------\n\n");

            rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
            rtbChatHistory.ScrollToCaret();
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            string userMessage = txtUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userMessage))
            {
                MessageBox.Show("Please type a message first.");
                txtUserInput.Focus();
                return;
            }

            try
            {
                activityLogService.LogActivity("User interaction: " + userMessage);
                conversationHistoryService.SaveMessage("User", userMessage);

                string intent = chatbotService.GetCommandIntent(userMessage);
                string response;

                switch (intent)
                {
                    case "activity":
                        response = "Here is your recent activity log.";
                        DisplayChatMessage(userMessage, response);
                        conversationHistoryService.SaveMessage("Bot", response);
                        OpenActivityLog();
                        break;

                    case "quiz":
                        response = "Let's test your cybersecurity knowledge!";
                        DisplayChatMessage(userMessage, response);
                        conversationHistoryService.SaveMessage("Bot", response);
                        OpenQuiz();
                        break;

                    case "task":
                        response = "I'll open your Task Assistant.";
                        DisplayChatMessage(userMessage, response);
                        conversationHistoryService.SaveMessage("Bot", response);
                        OpenTasks();
                        break;

                    default:
                        response = chatbotService.GetResponse(userMessage);
                        DisplayChatMessage(userMessage, response);
                        conversationHistoryService.SaveMessage("Bot", response);
                        break;
                }

                txtUserInput.Clear();
                txtUserInput.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Something went wrong:\n\n" + ex.Message,
                    "Chatbot Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayChatMessage(string userMessage, string botResponse)
        {
            rtbChatHistory.AppendText(
                "You: " + userMessage + Environment.NewLine +
                "Bot: " + botResponse + Environment.NewLine + Environment.NewLine);

            rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
            rtbChatHistory.ScrollToCaret();
        }

        private void OpenQuiz()
        {
            activityLogService.LogActivity("User opened the cybersecurity quiz.");

            using frmQuiz quizForm = new frmQuiz(activityLogService);
            quizForm.ShowDialog(this);
        }

        private void OpenTasks()
        {
            activityLogService.LogActivity("User opened the Task Assistant.");

            using frmTasks taskForm = new frmTasks(activityLogService);
            taskForm.ShowDialog(this);
        }

        private void OpenActivityLog()
        {
            activityLogService.LogActivity("User opened the activity log.");

            using frmActivityLog activityForm = new frmActivityLog(activityLogService);
            activityForm.ShowDialog(this);
        }

        private void btnActivityLog_Click(object? sender, EventArgs e)
        {
            OpenActivityLog();
        }

        private void btnOpenQuiz_Click(object? sender, EventArgs e)
        {
            OpenQuiz();
        }

        private void btnOpenTasks_Click(object? sender, EventArgs e)
        {
            OpenTasks();
        }

        private void btnViewHistory_Click(object? sender, EventArgs e)
        {
            try
            {
                activityLogService.LogActivity("User viewed conversation history.");

                using frmConversationHistory historyForm = new frmConversationHistory();
                historyForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open history:\n\n" + ex.Message);
            }
        }

        private void btnClearHistory_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Permanently delete all saved conversation history?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                conversationHistoryService.ClearConversationHistory();
                ShowWelcomeMessage();

                activityLogService.LogActivity("User cleared conversation history.");

                MessageBox.Show("Conversation history has been cleared.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not clear history:\n\n" + ex.Message);
            }

            txtUserInput.Focus();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            activityLogService.LogActivity("User reset the chatbot welcome screen.");
            ShowWelcomeMessage();
            txtUserInput.Clear();
            txtUserInput.Focus();
        }

        private void txtUserInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }
    }
}
