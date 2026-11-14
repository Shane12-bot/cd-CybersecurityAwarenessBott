
using System;
using System.Drawing;
using System.Windows.Forms;
using CybersecurityAwarenessBot.GUI.Services;

namespace CybersecurityAwarenessBot.GUI
{
    public partial class frmConversationHistory : Form
    {
        private readonly ConversationHistoryService historyService =
            new ConversationHistoryService();

        private readonly RichTextBox rtbHistory = new();
        private readonly Button btnRefresh = new();
        private readonly Button btnClear = new();
        private readonly Button btnClose = new();
        private readonly Label lblTitle = new();

        public frmConversationHistory()
        {
            InitializeComponent();

            CreateInterface();
            LoadHistory();
        }

        private void CreateInterface()
        {
            Text = "Conversation History";
            Size = new Size(850, 600);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(650, 450);

            lblTitle.Text = "SAVED CONVERSATION HISTORY";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(500, 35);

            rtbHistory.Location = new Point(20, 60);
            rtbHistory.Size = new Size(790, 410);
            rtbHistory.Anchor = AnchorStyles.Top |
                                AnchorStyles.Bottom |
                                AnchorStyles.Left |
                                AnchorStyles.Right;
            rtbHistory.ReadOnly = true;
            rtbHistory.Font = new Font("Segoe UI", 10);
            rtbHistory.BackColor = Color.White;

            btnRefresh.Text = "Refresh";
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.Location = new Point(20, 490);
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Click += btnRefresh_Click;

            btnClear.Text = "Clear History";
            btnClear.Size = new Size(130, 35);
            btnClear.Location = new Point(140, 490);
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Click += btnClear_Click;

            btnClose.Text = "Close";
            btnClose.Size = new Size(110, 35);
            btnClose.Location = new Point(700, 490);
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Click += btnClose_Click;

            Controls.Add(lblTitle);
            Controls.Add(rtbHistory);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
        }

        private void LoadHistory()
        {
            try
            {
                rtbHistory.Clear();

                var history =
                    historyService.GetConversationHistory(200);

                if (history.Count == 0)
                {
                    rtbHistory.Text =
                        "No saved conversation history was found.";

                    return;
                }

                foreach (var entry in history)
                {
                    rtbHistory.AppendText(
                        "Date: " +
                        entry.Timestamp.ToString("dd/MM/yyyy HH:mm:ss") +
                        Environment.NewLine);

                    rtbHistory.AppendText(
                        entry.Sender + ": " +
                        entry.Message +
                        Environment.NewLine);

                    rtbHistory.AppendText(
                        "---------------------------------------------" +
                        Environment.NewLine);
                }

                rtbHistory.SelectionStart =
                    rtbHistory.TextLength;

                rtbHistory.ScrollToCaret();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load conversation history.\n\n" +
                    ex.Message,
                    "History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete all saved conversation history?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                historyService.ClearConversationHistory();

                LoadHistory();

                MessageBox.Show(
                    "Conversation history has been cleared.",
                    "History Cleared",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not clear conversation history.\n\n" +
                    ex.Message,
                    "History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
