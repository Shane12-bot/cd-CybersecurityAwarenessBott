
using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBot.GUI.Services
{
    public class QuizQuestion
    {
        public string QuestionText { get; set; } = string.Empty;

        public List<string> Options { get; set; } = new List<string>();

        public string CorrectAnswer { get; set; } = string.Empty;

        public string Explanation { get; set; } = string.Empty;

        public QuizQuestion(
            string questionText,
            List<string> options,
            string correctAnswer,
            string explanation)
        {
            QuestionText = questionText;
            Options = options;
            CorrectAnswer = correctAnswer;
            Explanation = explanation;
        }
    }

    public class QuizAnswerResult
    {
        public string QuestionText { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public string CorrectAnswer { get; set; } = string.Empty;

        public string Explanation { get; set; } = string.Empty;

        public int Score { get; set; }

        public int QuestionNumber { get; set; }

        public int TotalQuestions { get; set; }

        public bool IsComplete { get; set; }

        public string FinalMessage { get; set; } = string.Empty;

        public QuizQuestion? NextQuestion { get; set; }
    }

    public class QuizService
    {
        private readonly List<QuizQuestion> questions =
            new List<QuizQuestion>
            {
                new QuizQuestion(
                    "What should you do if you receive an email asking for your password?",
                    new List<string> {
                        "A. Reply with your password",
                        "B. Delete the email",
                        "C. Report the email as phishing",
                        "D. Ignore the sender and click the link"
                    },
                    "C",
                    "Reporting phishing emails helps prevent scams. Never share your password through suspicious emails."),

                new QuizQuestion(
                    "Which password is the strongest?",
                    new List<string> {
                        "A. password123",
                        "B. Shane2005",
                        "C. 12345678",
                        "D. T9#mP!82vL@q"
                    },
                    "D",
                    "Strong passwords should be long, unique and difficult to guess."),

                new QuizQuestion(
                    "You should use the same password for all your online accounts.",
                    new List<string> { "True", "False" },
                    "FALSE",
                    "Using the same password everywhere puts multiple accounts at risk."),

                new QuizQuestion(
                    "What does HTTPS indicate when visiting a website?",
                    new List<string> {
                        "A. The website is guaranteed to be safe",
                        "B. The connection is encrypted",
                        "C. The website is free",
                        "D. The website cannot contain scams"
                    },
                    "B",
                    "HTTPS encrypts the connection but does not guarantee that a website is trustworthy."),

                new QuizQuestion(
                    "What is social engineering?",
                    new List<string> {
                        "A. Building computer networks",
                        "B. Manipulating people into revealing information",
                        "C. Updating computer software",
                        "D. Creating strong passwords"
                    },
                    "B",
                    "Social engineering uses deception to trick people into revealing sensitive information."),

                new QuizQuestion(
                    "Which is a common warning sign of a phishing message?",
                    new List<string> {
                        "A. An unexpected urgent request for personal information",
                        "B. A normal message from a friend",
                        "C. A regular software update",
                        "D. A saved document"
                    },
                    "A",
                    "Scammers often create urgency to pressure victims into clicking links or sharing information."),

                new QuizQuestion(
                    "Two-factor authentication adds another layer of account security.",
                    new List<string> { "True", "False" },
                    "TRUE",
                    "Two-factor authentication requires an additional verification step."),

                new QuizQuestion(
                    "What should you do if you suspect your password has been stolen?",
                    new List<string> {
                        "A. Keep using it",
                        "B. Share it with friends",
                        "C. Change it immediately and secure your account",
                        "D. Wait until someone contacts you"
                    },
                    "C",
                    "Change the compromised password immediately and check your account activity."),

                new QuizQuestion(
                    "Where should you download applications from?",
                    new List<string> {
                        "A. Unknown websites",
                        "B. Random links in messages",
                        "C. Unverified file-sharing sites",
                        "D. Official and trusted sources"
                    },
                    "D",
                    "Official app stores and verified websites reduce the risk of malicious software."),

                new QuizQuestion(
                    "It is safe to open every attachment received through email.",
                    new List<string> { "True", "False" },
                    "FALSE",
                    "Unexpected attachments may contain malware. Verify the sender first."),

                new QuizQuestion(
                    "Someone calls pretending to be your bank and asks for your PIN. What should you do?",
                    new List<string> {
                        "A. Give them your PIN",
                        "B. End the call and contact your bank using its official number",
                        "C. Send your PIN through WhatsApp",
                        "D. Ask them to call again tomorrow"
                    },
                    "B",
                    "Never reveal your PIN. Contact your bank using its official contact number."),

                new QuizQuestion(
                    "What should you do before clicking a suspicious link?",
                    new List<string> {
                        "A. Click it immediately",
                        "B. Forward it to everyone",
                        "C. Verify the message and destination through a trusted channel",
                        "D. Enter your login details"
                    },
                    "C",
                    "Verify suspicious links before interacting with them."),

                new QuizQuestion(
                    "You should install software updates to fix security weaknesses.",
                    new List<string> { "True", "False" },
                    "TRUE",
                    "Software updates often contain important security patches."),

                new QuizQuestion(
                    "What is the purpose of a password manager?",
                    new List<string> {
                        "A. To share passwords publicly",
                        "B. To create and securely store unique passwords",
                        "C. To remove all passwords",
                        "D. To access other people's accounts"
                    },
                    "B",
                    "A password manager helps generate and store strong, unique passwords."),

                new QuizQuestion(
                    "A stranger offers you a prize but asks for your banking details to claim it. What should you do?",
                    new List<string> {
                        "A. Provide your banking details",
                        "B. Send your PIN",
                        "C. Verify the offer and never share sensitive banking information",
                        "D. Forward the offer to friends"
                    },
                    "C",
                    "Unexpected prize offers may be scams. Never share your PIN, password or one-time password.")
            };

        private int currentQuestionIndex = 0;
        private int score = 0;
        private bool quizStarted = false;

        public int TotalQuestions => questions.Count;

        public int CurrentScore => score;

        public int CurrentQuestionNumber =>
            quizStarted ? currentQuestionIndex + 1 : 0;

        public bool IsQuizStarted => quizStarted;

        public QuizQuestion StartQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
            quizStarted = true;

            return questions[currentQuestionIndex];
        }

        public QuizQuestion? GetCurrentQuestion()
        {
            if (!quizStarted ||
                currentQuestionIndex >= questions.Count)
            {
                return null;
            }

            return questions[currentQuestionIndex];
        }

        public QuizAnswerResult SubmitAnswer(string userAnswer)
        {
            if (!quizStarted)
            {
                throw new InvalidOperationException(
                    "Please start the quiz before submitting an answer.");
            }

            if (currentQuestionIndex >= questions.Count)
            {
                throw new InvalidOperationException(
                    "The quiz has already been completed.");
            }

            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                throw new ArgumentException(
                    "Please select or enter an answer.");
            }

            QuizQuestion question = questions[currentQuestionIndex];

            string answer = userAnswer.Trim();

            // Accept answers such as A, A. or A. Reply with your password.
            if (answer.Length >= 2 &&
                char.IsLetter(answer[0]) &&
                answer[1] == '.')
            {
                answer = answer.Substring(0, 1);
            }
            else
            {
                foreach (string option in question.Options)
                {
                    if (string.Equals(
                        answer,
                        option,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        answer = option;
                        break;
                    }

                    if (option.Length > 2 &&
                        option[1] == '.' &&
                        string.Equals(
                            answer,
                            option.Substring(3).Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        answer = option.Substring(0, 1);
                        break;
                    }
                }
            }

            bool isCorrect = string.Equals(
                answer,
                question.CorrectAnswer,
                StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                score++;
            }

            int answeredQuestionNumber = currentQuestionIndex + 1;

            currentQuestionIndex++;

            bool isComplete = currentQuestionIndex >= questions.Count;

            if (isComplete)
            {
                quizStarted = false;
            }

            return new QuizAnswerResult
            {
                QuestionText = question.QuestionText,
                IsCorrect = isCorrect,
                CorrectAnswer = question.CorrectAnswer,
                Explanation = question.Explanation,
                Score = score,
                QuestionNumber = answeredQuestionNumber,
                TotalQuestions = questions.Count,
                IsComplete = isComplete,
                FinalMessage = isComplete
                    ? GetPerformanceMessage()
                    : string.Empty,
                NextQuestion = isComplete
                    ? null
                    : questions[currentQuestionIndex]
            };
        }

        private string GetPerformanceMessage()
        {
            double percentage =
                (double)score / questions.Count * 100;

            if (percentage >= 80)
            {
                return "Excellent work! You're a cybersecurity pro! " +
                       "You understand many important online safety practices.";
            }

            if (percentage >= 60)
            {
                return "Well done! You have a good understanding of cybersecurity. " +
                       "Keep practising to improve your knowledge.";
            }

            if (percentage >= 40)
            {
                return "Good effort! Keep studying cybersecurity to protect yourself online.";
            }

            return "Keep learning to stay safe online! " +
                   "Review the explanations and try the quiz again.";
        }

        public void ResetQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
            quizStarted = false;
        }
    }
}

