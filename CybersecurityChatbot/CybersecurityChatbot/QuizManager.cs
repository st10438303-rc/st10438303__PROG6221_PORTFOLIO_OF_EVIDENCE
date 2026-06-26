// Services/QuizManager.cs
using System;
using System.Collections.Generic;

namespace CybersecurityChatbotWPF.Services
{
    public class QuizManager
    {
        private List<QuizQuestion> questions;
        private int currentIndex;
        private int score;

        public int Score => score;
        public int TotalQuestions => questions?.Count ?? 0;
        public int CurrentQuestionNumber => currentIndex + 1;

        public QuizManager()
        {
            InitializeQuestions();
            currentIndex = 0;
            score = 0;
        }

        public void InitializeQuiz()
        {
            currentIndex = 0;
            score = 0;
        }

        private void InitializeQuestions()
        {
            questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    Options = new List<string>
                    {
                        "A) Reply with your password",
                        "B) Delete the email",
                        "C) Report the email as phishing",
                        "D) Ignore it"
                    },
                    CorrectAnswer = "C",
                    Explanation = "Never share your password via email. Legitimate companies will never ask for your password. Report phishing emails to help protect others."
                },
                new QuizQuestion
                {
                    QuestionText = "Which of the following is a strong password?",
                    Options = new List<string>
                    {
                        "A) password123",
                        "B) 12345678",
                        "C) MyBirthday1990",
                        "D) S3cure#P@ssw0rd!"
                    },
                    CorrectAnswer = "D",
                    Explanation = "A strong password uses a mix of uppercase and lowercase letters, numbers, and special characters. Avoid using personal information or common words."
                },
                new QuizQuestion
                {
                    QuestionText = "What is two-factor authentication (2FA)?",
                    Options = new List<string>
                    {
                        "A) Using two different passwords",
                        "B) A security method that requires two verification factors",
                        "C) Changing your password twice a year",
                        "D) Two people needed to access an account"
                    },
                    CorrectAnswer = "B",
                    Explanation = "2FA adds an extra layer of security by requiring two different verification methods, such as a password and a code sent to your phone."
                },
                new QuizQuestion
                {
                    QuestionText = "What is the best way to identify a phishing attempt?",
                    Options = new List<string>
                    {
                        "A) Check the sender's email address carefully",
                        "B) Click on all links to verify them",
                        "C) Reply to ask for more information",
                        "D) Forward it to your friends"
                    },
                    CorrectAnswer = "A",
                    Explanation = "Always verify the sender's email address. Phishing emails often use fake addresses that look similar to legitimate ones."
                },
                new QuizQuestion
                {
                    QuestionText = "Why should you use different passwords for different accounts?",
                    Options = new List<string>
                    {
                        "A) It's easier to remember",
                        "B) It prevents a single breach from compromising multiple accounts",
                        "C) It's required by law",
                        "D) It makes passwords stronger"
                    },
                    CorrectAnswer = "B",
                    Explanation = "Using unique passwords for each account means that if one account is compromised, your other accounts remain safe."
                },
                new QuizQuestion
                {
                    QuestionText = "What should you do with unused accounts?",
                    Options = new List<string>
                    {
                        "A) Keep them just in case",
                        "B) Delete or deactivate them",
                        "C) Share them with friends",
                        "D) Use them for testing"
                    },
                    CorrectAnswer = "B",
                    Explanation = "Unused accounts can become security risks. Always delete or deactivate accounts you no longer use."
                },
                new QuizQuestion
                {
                    QuestionText = "What is the purpose of antivirus software?",
                    Options = new List<string>
                    {
                        "A) To speed up your computer",
                        "B) To protect against malware and viruses",
                        "C) To create backups",
                        "D) To manage passwords"
                    },
                    CorrectAnswer = "B",
                    Explanation = "Antivirus software helps detect and remove malicious software (malware) that could compromise your system and data."
                },
                new QuizQuestion
                {
                    QuestionText = "Which is a safe browsing practice?",
                    Options = new List<string>
                    {
                        "A) Clicking on pop-up ads",
                        "B) Downloading files from unknown sources",
                        "C) Using HTTPS websites",
                        "D) Sharing your location publicly"
                    },
                    CorrectAnswer = "C",
                    Explanation = "HTTPS websites encrypt your connection, making it safer to transmit data. Always check for the padlock icon in your browser."
                },
                new QuizQuestion
                {
                    QuestionText = "What is social engineering in cybersecurity?",
                    Options = new List<string>
                    {
                        "A) Designing social media content",
                        "B) Manipulating people into revealing confidential information",
                        "C) Creating engineering problems",
                        "D) Social media engineering"
                    },
                    CorrectAnswer = "B",
                    Explanation = "Social engineering is a psychological attack that tricks people into giving up sensitive information. Always be cautious of unexpected requests for information."
                },
                new QuizQuestion
                {
                    QuestionText = "How often should you update your software?",
                    Options = new List<string>
                    {
                        "A) Never, it's not important",
                        "B) Once a year",
                        "C) Regularly as updates become available",
                        "D) Only when you get a virus"
                    },
                    CorrectAnswer = "C",
                    Explanation = "Software updates often contain security patches that fix vulnerabilities. Always install updates when they become available."
                },
                new QuizQuestion
                {
                    QuestionText = "What should you do if you suspect your account has been hacked?",
                    Options = new List<string>
                    {
                        "A) Wait and see if it gets better",
                        "B) Change your password immediately and contact support",
                        "C) Post about it on social media",
                        "D) Keep using the account"
                    },
                    CorrectAnswer = "B",
                    Explanation = "Immediately change your password and contact the service provider's support team. Quick action can prevent further damage."
                },
                new QuizQuestion
                {
                    QuestionText = "Which of the following is NOT a form of malware?",
                    Options = new List<string>
                    {
                        "A) Virus",
                        "B) Firewall",
                        "C) Trojan Horse",
                        "D) Spyware"
                    },
                    CorrectAnswer = "B",
                    Explanation = "A firewall is a security system that monitors network traffic. It's designed to protect against malware, not a form of malware itself."
                }
            };
        }

        public QuizQuestion GetNextQuestion()
        {
            if (currentIndex >= questions.Count)
                return null;

            return questions[currentIndex];
        }

        public bool CheckAnswer(string answer)
        {
            if (currentIndex >= questions.Count)
                return false;

            bool isCorrect = questions[currentIndex].CorrectAnswer == answer;
            if (isCorrect)
                score++;

            currentIndex++;
            return isCorrect;
        }

        public string GetCorrectAnswer()
        {
            if (currentIndex - 1 < 0 || currentIndex - 1 >= questions.Count)
                return "";

            return questions[currentIndex - 1].CorrectAnswer;
        }

        public string GetCurrentExplanation()
        {
            if (currentIndex - 1 < 0 || currentIndex - 1 >= questions.Count)
                return "";

            return questions[currentIndex - 1].Explanation;
        }
    }

    public class QuizQuestion
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public string Explanation { get; set; }
    }
}
