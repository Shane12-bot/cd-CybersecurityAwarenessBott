
using System.Drawing;
using System.Windows.Forms;

namespace CybersecurityAwarenessBot.GUI
{
    partial class frmTasks
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTasksTitle = new Label();
            label1 = new Label();
            txtTaskTitle = new TextBox();
            label2 = new Label();
            txtTaskDescription = new TextBox();
            label3 = new Label();
            dtpReminderDate = new DateTimePicker();
            btnAddTask = new Button();
            dgvTasks = new DataGridView();
            btnCompleteTask = new Button();
            btnDeleteTask = new Button();
            btnRefreshTasks = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();

            // lblTasksTitle
            lblTasksTitle.AutoSize = true;
            lblTasksTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTasksTitle.Location = new Point(25, 15);
            lblTasksTitle.Name = "lblTasksTitle";
            lblTasksTitle.Size = new Size(300, 30);
            lblTasksTitle.Text = "CYBERSECURITY TASK ASSISTANT";

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(25, 65);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.Text = "Task Title:";

            // txtTaskTitle
            txtTaskTitle.Location = new Point(120, 62);
            txtTaskTitle.Name = "txtTaskTitle";
            txtTaskTitle.Size = new Size(400, 23);

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(25, 105);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.Text = "Description:";

            // txtTaskDescription
            txtTaskDescription.Location = new Point(120, 102);
            txtTaskDescription.Multiline = true;
            txtTaskDescription.ScrollBars = ScrollBars.Vertical;
            txtTaskDescription.Name = "txtTaskDescription";
            txtTaskDescription.Size = new Size(400, 55);

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(25, 175);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.Text = "Reminder Date:";

            // dtpReminderDate
            dtpReminderDate.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpReminderDate.Format = DateTimePickerFormat.Custom;
            dtpReminderDate.Location = new Point(120, 172);
            dtpReminderDate.Name = "dtpReminderDate";
            dtpReminderDate.ShowCheckBox = true;
            dtpReminderDate.Size = new Size(200, 23);

            // btnAddTask
            btnAddTask.Location = new Point(120, 210);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(110, 30);
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;

            // dgvTasks
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Location = new Point(25, 260);
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(730, 180);

            // btnCompleteTask
            btnCompleteTask.Location = new Point(25, 455);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(145, 30);
            btnCompleteTask.Text = "Mark Completed";
            btnCompleteTask.UseVisualStyleBackColor = true;

            // btnDeleteTask
            btnDeleteTask.Location = new Point(185, 455);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(120, 30);
            btnDeleteTask.Text = "Delete Task";
            btnDeleteTask.UseVisualStyleBackColor = true;

            // btnRefreshTasks
            btnRefreshTasks.Location = new Point(320, 455);
            btnRefreshTasks.Name = "btnRefreshTasks";
            btnRefreshTasks.Size = new Size(130, 30);
            btnRefreshTasks.Text = "Refresh Tasks";
            btnRefreshTasks.UseVisualStyleBackColor = true;

            // frmTasks
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 510);
            Controls.Add(btnRefreshTasks);
            Controls.Add(btnDeleteTask);
            Controls.Add(btnCompleteTask);
            Controls.Add(dgvTasks);
            Controls.Add(btnAddTask);
            Controls.Add(dtpReminderDate);
            Controls.Add(label3);
            Controls.Add(txtTaskDescription);
            Controls.Add(label2);
            Controls.Add(txtTaskTitle);
            Controls.Add(label1);
            Controls.Add(lblTasksTitle);
            Name = "frmTasks";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cybersecurity Task Assistant";

            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTasksTitle;
        private Label label1;
        private TextBox txtTaskTitle;
        private Label label2;
        private TextBox txtTaskDescription;
        private Label label3;
        private DateTimePicker dtpReminderDate;
        private Button btnAddTask;
        private DataGridView dgvTasks;
        private Button btnCompleteTask;
        private Button btnDeleteTask;
        private Button btnRefreshTasks;
    }
}
