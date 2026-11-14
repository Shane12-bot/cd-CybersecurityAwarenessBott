
using System;
using System.Drawing;
using System.Windows.Forms;
using CybersecurityAwarenessBot.GUI.Services;

namespace CybersecurityAwarenessBot.GUI
{
    public class frmActivityLog : Form
    {
        private readonly ActivityLogService activityLogService;

        private Label lblTitle = null!;
        private Label lblCount = null!;
        private TextBox txtSearch = null!;
        private ListBox lstActivities = null!;
        private Button btnSearch = null!;
        private Button btnRefresh = null!;

        public frmActivityLog(ActivityLogService service)
        {
            activityLogService = service;

            InitializeForm();
            LoadActivities();
        }

        private void InitializeForm()
        {
            Text = "Cybersecurity Activity Log";
            Size = new Size(750, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);

            lblTitle = new Label
            {
                Text = "Activity Log",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(25, 75),
                Size = new Size(450, 30),
                PlaceholderText = "Search activities..."
            };

            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(490, 73),
                Size = new Size(90, 32)
            };
            btnSearch.Click += (sender, e) =>
                LoadActivities(txtSearch.Text);

            btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(590, 73),
                Size = new Size(100, 32)
            };
            btnRefresh.Click += (sender, e) =>
            {
                txtSearch.Clear();
                LoadActivities();
            };

            lblCount = new Label
            {
                Text = "Total activities: 0",
                Location = new Point(25, 120),
                AutoSize = true
            };

            lstActivities = new ListBox
            {
                Location = new Point(25, 155),
                Size = new Size(665, 270),
                Font = new Font("Consolas", 9),
                HorizontalScrollbar = true
            };

            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnRefresh);
            Controls.Add(lblCount);
            Controls.Add(lstActivities);
        }

        private void LoadActivities(string searchKeyword = "")
        {
            try
            {
                lstActivities.Items.Clear();

                var activities = string.IsNullOrWhiteSpace(searchKeyword)
                    ? activityLogService.GetRecentActivities(10)
                    : activityLogService.SearchActivities(searchKeyword);

                lblCount.Text =
                    "Total activities: " +
                    activityLogService.GetActivityCount();

                if (activities.Count == 0)
                {
                    lstActivities.Items.Add(
                        string.IsNullOrWhiteSpace(searchKeyword)
                            ? "No activities have been recorded yet."
                            : "No activities matched your search.");

                    return;
                }

                foreach (var activity in activities)
                {
                    lstActivities.Items.Add(
                        $"{activity.Timestamp:dd/MM/yyyy HH:mm:ss} - {activity.Activity}");
                }
            }
            catch (Exception ex)
            {
                lstActivities.Items.Clear();

                lstActivities.Items.Add(
                    "Unable to load activities. Check your database connection.");

                lblCount.Text = "Activity log unavailable.";

                MessageBox.Show(
                    "Could not load the activity log.\n\n" + ex.Message,
                    "Activity Log Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}


