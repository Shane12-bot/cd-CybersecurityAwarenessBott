
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CybersecurityAwarenessBot.GUI.Services;

namespace CybersecurityAwarenessBot.GUI
{
    public partial class frmQuiz : Form
    {
        private readonly ActivityLogService? activityLogService;

        private readonly List<QuizQuestion> questions = new()
        {
            new QuizQuestion("What is phishing?",
                new[] { "A computer game", "A fraudulent attempt to steal information", "A type of antivirus", "A programming language" },
                1, "Phishing uses fake messages or websites to steal personal information."),

            new QuizQuestion("Which password is the strongest?",
                new[] { "123456", "password", "John2005", "T9#kL2!pQ8@z" },
                3, "A strong password is long, unique and difficult to guess."),

            new QuizQuestion("What should you do with a suspicious email attachment?",
                new[] { "Open it immediately", "Forward it to everyone", "Avoid opening it and verify the sender", "Download it twice" },
                2, "Unexpected attachments may contain malware."),

            new QuizQuestion("What does antivirus software help protect against?",
                new[] { "Malware", "Bad weather", "Power cuts", "Slow typing" },
                0, "Antivirus software helps detect and remove malicious software."),

            new QuizQuestion("What is multi-factor authentication?",
                new[] { "Using one password everywhere", "An additional identity verification step", "Sharing your password", "Turning off security" },
                1, "Multi-factor authentication adds another layer of account protection."),

            new QuizQuestion("Is it safe to use the same password for every account?",
                new[] { "Yes", "Only for social media", "No", "Only on public Wi-Fi" },
                2, "Using different passwords prevents one compromised account from exposing all your accounts."),

            new QuizQuestion("What should you do before clicking a link?",
                new[] { "Check where it leads", "Click immediately", "Share it", "Disable your antivirus" },
                0, "Check the link carefully and verify that the website is legitimate."),

            new QuizQuestion("What is malware?",
                new[] { "Malicious software", "A computer screen", "A secure password", "A search engine" },
                0, "Malware is software designed to damage, disrupt or gain unauthorised access to systems."),

            new QuizQuestion("Why should you update your software?",
                new[] { "To remove all your files", "To improve security and fix vulnerabilities", "To share passwords", "To disable protection" },
                1, "Updates often fix security weaknesses that attackers could exploit."),

            new QuizQuestion("What should you do when using public Wi-Fi?",
                new[] { "Access every banking link", "Share passwords", "Avoid sensitive activities on unsecured networks", "Disable all security" },
                2, "Unsecured public networks can expose your information. Avoid sensitive activities unless properly protected."),

            new QuizQuestion("What is identity theft?",
                new[] { "Creating a new email", "Someone using another person's personal information without permission", "Changing a password", "Installing updates" },
                1, "Identity theft involves using another person's personal information fraudulently."),

            new QuizQuestion("What should you do if you suspect your account has been hacked?",
                new[] { "Ignore it", "Share your password", "Change your password and secure the account", "Delete your computer" },
                2, "Change your password immediately, secure your account and report suspicious activity.")
        };

        private int currentQuestion = 0;
        private int score = 0;
        private bool answerSubmitted = false;

        // Renamed controls to avoid Designer naming conflicts.
        private Label quizLblTitle = null!;
        private Label quizLblProgress = null!;
        private Label quizLblQuestion = null!;
        private Label quizLblFeedback = null!;
        private Label quizLblScore = null!;
        private RadioButton[] answerOptions = null!;
        private Button quizBtnNext = null!;

        public frmQuiz(ActivityLogService? logService = null)
        {
            InitializeComponent();

            activityLogService = logService;

            BuildQuizInterface();
            LoadQuestion();
        }

        private void BuildQuizInterface()
        {
            Text = "Cybersecurity Awareness Quiz";
            Size = new Size(750, 570);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(650, 500);
            BackColor = Color.FromArgb(245, 247, 250);

            quizLblTitle = new Label
            {
                Text = "CYBERSECURITY AWARENESS QUIZ",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 55, 90),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 65
            };

            quizLblProgress = new Label
            {
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(35, 85),
                Size = new Size(650, 30)
            };

            quizLblQuestion = new Label
            {
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(35, 130),
                Size = new Size(650, 75)
            };

            answerOptions = new RadioButton[4];

            for (int i = 0; i < answerOptions.Length; i++)
            {
                answerOptions[i] = new RadioButton
                {
                    Font = new Font("Segoe UI", 11),
                    Location = new Point(55, 225 + (i * 45)),
                    Size = new Size(620, 35),
                    AutoSize = false
                };

                Controls.Add(answerOptions[i]);
            }

            quizLblFeedback = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(35, 415),
                Size = new Size(650, 55),
                ForeColor = Color.DarkGreen
            };

            quizLblScore = new Label
            {
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(35, 475),
                Size = new Size(300, 30)
            };

            quizBtnNext = new Button
            {
                Text = "Submit Answer",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(510, 470),
                Size = new Size(175, 40),
                BackColor = Color.FromArgb(30, 70, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            quizBtnNext.Click += btnNext_Click;

            Controls.Add(quizLblTitle);
            Controls.Add(quizLblProgress);
            Controls.Add(quizLblQuestion);
            Controls.Add(quizLblFeedback);
            Controls.Add(quizLblScore);
            Controls.Add(quizBtnNext);
        }

        private void LoadQuestion()
        {
            answerSubmitted = false;

            QuizQuestion question = questions[currentQuestion];

            quizLblProgress.Text = "Question " +
                (currentQuestion + 1) + " of " + questions.Count;

            quizLblQuestion.Text = question.Question;

            foreach (RadioButton option in answerOptions)
            {
                option.Visible = true;
                option.Enabled = true;
                option.Checked = false;
            }

            for (int i = 0; i < answerOptions.Length; i++)
            {
                answerOptions[i].Text = question.Options[i];
            }

            quizLblFeedback.Text = "";
            quizLblScore.Text = "Current score: " + score;
            quizBtnNext.Text = "Submit Answer";
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (currentQuestion >= questions.Count)
            {
                RestartQuiz();
                return;
            }

            if (!answerSubmitted)
            {
                int selectedAnswer = -1;

                for (int i = 0; i < answerOptions.Length; i++)
                {
                    if (answerOptions[i].Checked)
                    {
                        selectedAnswer = i;
                        break;
                    }
                }

                if (selectedAnswer == -1)
                {
                    MessageBox.Show(
                        "Please select an answer before continuing.",
                        "No Answer Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                QuizQuestion question = questions[currentQuestion];

                if (selectedAnswer == question.CorrectAnswer)
                {
                    score++;
                    quizLblFeedback.ForeColor = Color.DarkGreen;
                    quizLblFeedback.Text = "Correct! " + question.Explanation;
                }
                else
                {
                    quizLblFeedback.ForeColor = Color.DarkRed;
                    quizLblFeedback.Text = "Incorrect. " + question.Explanation;
                }

                answerSubmitted = true;

                foreach (RadioButton option in answerOptions)
                {
                    option.Enabled = false;
                }

                quizLblScore.Text = "Current score: " + score;

                quizBtnNext.Text = currentQuestion == questions.Count - 1
                    ? "View Results"
                    : "Next Question";
            }
            else
            {
                if (currentQuestion < questions.Count - 1)
                {
                    currentQuestion++;
                    LoadQuestion();
                }
                else
                {
                    ShowResults();
                }
            }
        }

        private void ShowResults()
        {
            double percentage = (double)score / questions.Count * 100;

            quizLblProgress.Text = "Quiz Completed!";
            quizLblQuestion.Text =
                "You have completed the Cybersecurity Awareness Quiz.";

            foreach (RadioButton option in answerOptions)
            {
                option.Visible = false;
            }

            quizLblFeedback.ForeColor = Color.DarkGreen;
            quizLblFeedback.Text =
                "Your final result: " + score + " out of " +
                questions.Count + "\nPercentage: " +
                percentage.ToString("0") + "%";

            quizLblScore.Text = percentage >= 70
                ? "Excellent work! Keep practising."
                : "Keep learning and improving your cybersecurity knowledge.";

            quizBtnNext.Text = "Restart Quiz";

            currentQuestion = questions.Count;

            activityLogService?.LogActivity(
                "Cybersecurity quiz completed. Score: " +
                score + "/" + questions.Count);
        }

        private void RestartQuiz()
        {
            currentQuestion = 0;
            score = 0;

            LoadQuestion();
        }

        private class QuizQuestion
        {
            public string Question { get; }
            public string[] Options { get; }
            public int CorrectAnswer { get; }
            public string Explanation { get; }

            public QuizQuestion(
                string question,
                string[] options,
                int correctAnswer,
                string explanation)
            {
                Question = question;
                Options = options;
                CorrectAnswer = correctAnswer;
                Explanation = explanation;
            }
        }
    }
}
