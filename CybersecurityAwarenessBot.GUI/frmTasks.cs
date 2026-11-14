
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CybersecurityAwarenessBot.GUI.Services;

namespace CybersecurityAwarenessBot.GUI
{
    public partial class frmTasks : Form
    {
        private readonly TaskService taskService = new TaskService();
        private readonly ActivityLogService? activityLogService;

        private readonly System.Windows.Forms.Timer reminderTimer =
            new System.Windows.Forms.Timer();

        public frmTasks(ActivityLogService? logService = null)
        {
            InitializeComponent();

            activityLogService = logService;

            Load += frmTasks_Load;
            FormClosed += frmTasks_FormClosed;

            btnAddTask.Click += btnAddTask_Click;
            btnCompleteTask.Click += btnCompleteTask_Click;
            btnDeleteTask.Click += btnDeleteTask_Click;
            btnRefreshTasks.Click += btnRefreshTasks_Click;

            reminderTimer.Interval = 60000;
            reminderTimer.Tick += reminderTimer_Tick;
        }

        private void frmTasks_Load(object? sender, EventArgs e)
        {
            SetupTaskGrid();
            LoadTasks();
            CheckDueReminders();

            reminderTimer.Start();
        }

        private void frmTasks_FormClosed(object? sender, FormClosedEventArgs e)
        {
            reminderTimer.Stop();
            reminderTimer.Dispose();
        }

        private void SetupTaskGrid()
        {
            dgvTasks.AutoGenerateColumns = false;
            dgvTasks.Columns.Clear();

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TaskId",
                HeaderText = "ID",
                DataPropertyName = "TaskId",
                Visible = false
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "Task Title",
                DataPropertyName = "Title",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReminderDate",
                HeaderText = "Reminder",
                DataPropertyName = "ReminderDate",
                DefaultCellStyle = { Format = "yyyy-MM-dd HH:mm" }
            });

            dgvTasks.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsCompleted",
                HeaderText = "Completed",
                DataPropertyName = "IsCompleted"
            });

            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.MultiSelect = false;
            dgvTasks.ReadOnly = true;
            dgvTasks.AllowUserToAddRows = false;
        }

        private void btnAddTask_Click(object? sender, EventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            string description = txtTaskDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show(
                    "Please enter a task title.",
                    "Missing Task Title",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTaskTitle.Focus();
                return;
            }

            DateTime? reminderDate = dtpReminderDate.Checked
                ? dtpReminderDate.Value
                : (DateTime?)null;

            if (reminderDate.HasValue &&
                reminderDate.Value < DateTime.Now)
            {
                DialogResult confirmation = MessageBox.Show(
                    "The reminder date is in the past. Do you still want to save this task?",
                    "Past Reminder Date",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                    return;
            }

            CybersecurityTask newTask = new CybersecurityTask
            {
                Title = title,
                Description = description,
                ReminderDate = reminderDate,
                IsCompleted = false
            };

            try
            {
                taskService.AddTask(newTask);

                activityLogService?.LogActivity("Task added: " + title);

                if (reminderDate.HasValue)
                {
                    activityLogService?.LogActivity(
                        "Reminder scheduled for " + title +
                        " at " + reminderDate.Value.ToString("dd/MM/yyyy HH:mm"));
                }

                MessageBox.Show(
                    "Your cybersecurity task has been saved.",
                    "Task Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtTaskTitle.Clear();
                txtTaskDescription.Clear();
                dtpReminderDate.Checked = false;

                LoadTasks();
                txtTaskTitle.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The task could not be saved. Please check your database connection.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadTasks()
        {
            try
            {
                List<CybersecurityTask> tasks = taskService.GetAllTasks();

                dgvTasks.DataSource = null;
                dgvTasks.DataSource = tasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tasks could not be loaded. Please check the MySQL connection.\n\n" +
                    ex.Message,
                    "Database Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCompleteTask_Click(object? sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null ||
                dgvTasks.CurrentRow.DataBoundItem is not CybersecurityTask selectedTask)
            {
                MessageBox.Show(
                    "Please select a task first.",
                    "No Task Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (selectedTask.IsCompleted)
            {
                MessageBox.Show("This task is already completed.");
                return;
            }

            try
            {
                taskService.MarkTaskCompleted(selectedTask.TaskId);

                activityLogService?.LogActivity(
                    "Task marked as completed: " + selectedTask.Title);

                MessageBox.Show(
                    "Task marked as completed.",
                    "Task Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update the task.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTask_Click(object? sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null ||
                dgvTasks.CurrentRow.DataBoundItem is not CybersecurityTask selectedTask)
            {
                MessageBox.Show(
                    "Please select a task to delete.",
                    "No Task Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                taskService.DeleteTask(selectedTask.TaskId);

                activityLogService?.LogActivity(
                    "Task deleted: " + selectedTask.Title);

                MessageBox.Show(
                    "Task deleted successfully.",
                    "Task Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete the task.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefreshTasks_Click(object? sender, EventArgs e)
        {
            LoadTasks();
            CheckDueReminders();

            activityLogService?.LogActivity(
                "User refreshed the task list.");
        }

        private void reminderTimer_Tick(object? sender, EventArgs e)
        {
            CheckDueReminders();
        }

        private void CheckDueReminders()
        {
            try
            {
                List<CybersecurityTask> dueTasks =
                    taskService.GetDueReminders();

                foreach (CybersecurityTask task in dueTasks)
                {
                    activityLogService?.LogActivity(
                        "Reminder due for task: " + task.Title);

                    MessageBox.Show(
                        "Reminder: " + task.Title +
                        "\n\n" + task.Description,
                        "Cybersecurity Task Reminder",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                activityLogService?.LogActivity(
                    "Reminder check failed: " + ex.Message);
            }
        }
    }
}
