// MainWindow.xaml.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CybersecurityChatbotWPF.Models;
using CybersecurityChatbotWPF.Services;
using CybersecurityChatbotWPF.Database;

namespace CybersecurityChatbotWPF
{
    public partial class MainWindow : Window
    {
        private ResponseEngine responseEngine;
        private AudioService audioService;
        private ConversationService conversationService;
        private SentimentService sentimentService;
        private UserMemory memory;
        private DatabaseHelper dbHelper;
        private ActivityLogger activityLogger;
        private QuizManager quizManager;

        private bool awaitingName = true;
        private bool isQuizMode = false;
        private bool isTaskMode = false;

        public MainWindow()
        {
            InitializeComponent();

            responseEngine = new ResponseEngine();
            audioService = new AudioService();
            conversationService = new ConversationService();
            sentimentService = new SentimentService();
            memory = conversationService.Memory;
            dbHelper = new DatabaseHelper();
            activityLogger = new ActivityLogger();
            quizManager = new QuizManager();

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            audioService.PlayGreeting("greeting.wav");
            await AddBotMessage("Welcome to Cybersecurity Awareness Bot!");
            await AddBotMessage("Before we begin, what is your name?");
            MessageTextBox.Focus();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserInput();
        }

        private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(MessageTextBox.Text))
            {
                e.Handled = true;
                await ProcessUserInput();
            }
        }

        private async System.Threading.Tasks.Task ProcessUserInput()
        {
            string userInput = MessageTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput)) return;

            MessageTextBox.Clear();

            // Add user message
            AddUserMessage(userInput);

            // Check for exit commands
            if (userInput.ToLower() == "exit" || userInput.ToLower() == "bye")
            {
                await AddBotMessage($"Goodbye, {memory.Name}! Stay safe online!");
                await System.Threading.Tasks.Task.Delay(1000);
                Close();
                return;
            }

            // Check for activity log request
            if (IsActivityLogRequest(userInput))
            {
                await ShowActivityLog();
                return;
            }

            // Capture user name
            if (awaitingName)
            {
                memory.Name = userInput;
                awaitingName = false;
                await AddBotMessage($"Nice to meet you, {memory.Name}! I'm here to help you stay safe online.");
                await AddBotMessage("You can ask me about cybersecurity, manage tasks, or play a quiz!");
                await AddBotMessage("Try: 'Add task', 'Start quiz', or ask about passwords/phishing!");
                return;
            }

            // Check for quiz commands
            if (IsQuizCommand(userInput))
            {
                await StartQuiz();
                return;
            }

            // Check for task management commands
            if (IsTaskCommand(userInput))
            {
                await HandleTaskCommand(userInput);
                return;
            }

            // Process regular conversation
            await ProcessRegularConversation(userInput);
        }

        private bool IsActivityLogRequest(string input)
        {
            string lower = input.ToLower();
            return lower.Contains("show activity log") ||
                   lower.Contains("what have you done") ||
                   lower.Contains("activity log") ||
                   lower.Contains("show log");
        }

        private bool IsQuizCommand(string input)
        {
            string lower = input.ToLower();
            return lower.Contains("start quiz") ||
                   lower.Contains("begin quiz") ||
                   lower.Contains("play quiz") ||
                   lower.Contains("quiz");
        }

        private bool IsTaskCommand(string input)
        {
            string lower = input.ToLower();
            return lower.Contains("add task") ||
                   lower.Contains("new task") ||
                   lower.Contains("delete task") ||
                   lower.Contains("complete task") ||
                   lower.Contains("show tasks") ||
                   lower.Contains("list tasks") ||
                   lower.Contains("task");
        }

        private async System.Threading.Tasks.Task HandleTaskCommand(string input)
        {
            string lower = input.ToLower();

            if (lower.Contains("add task") || lower.Contains("new task"))
            {
                await AddTask(input);
            }
            else if (lower.Contains("complete task"))
            {
                await CompleteTask(input);
            }
            else if (lower.Contains("delete task"))
            {
                await DeleteTask(input);
            }
            else if (lower.Contains("show tasks") || lower.Contains("list tasks"))
            {
                await ShowTasks();
            }
            else
            {
                await AddBotMessage("I can help you manage tasks! Try: 'Add task', 'Show tasks', 'Complete task', or 'Delete task'.");
            }
        }

        private async System.Threading.Tasks.Task AddTask(string input)
        {
            // Extract task description
            string taskDescription = ExtractTaskDescription(input);

            if (string.IsNullOrEmpty(taskDescription))
            {
                await AddBotMessage("Please specify what task you'd like to add. For example: 'Add task - Review privacy settings'");
                return;
            }

            await AddBotMessage($"Task added: '{taskDescription}'. Would you like to set a reminder? (Yes/No)");

            // Set task mode
            isTaskMode = true;
            memory.LastTopic = "task_add";
            memory.TempTaskDescription = taskDescription;
        }

        private async System.Threading.Tasks.Task HandleReminderResponse(string input)
        {
            if (input.ToLower().Contains("yes"))
            {
                await AddBotMessage("When would you like the reminder? (e.g., 'in 3 days' or 'tomorrow' or a specific date)");
                memory.LastTopic = "task_reminder";
            }
            else if (input.ToLower().Contains("no"))
            {
                // Add task without reminder
                string taskDesc = memory.TempTaskDescription;
                dbHelper.AddTask(taskDesc, taskDesc);
                activityLogger.LogAction($"Task added: '{taskDesc}' (No reminder)");
                await AddBotMessage($"Task added successfully! You can view it with 'Show tasks'.");
                isTaskMode = false;
                memory.TempTaskDescription = null;
            }
            else
            {
                await AddBotMessage("Please respond with 'Yes' or 'No'.");
            }
        }

        private async System.Threading.Tasks.Task HandleReminderDate(string input)
        {
            DateTime? reminderDate = ParseReminderDate(input);

            if (reminderDate.HasValue)
            {
                string taskDesc = memory.TempTaskDescription;
                dbHelper.AddTask(taskDesc, taskDesc, reminderDate);
                activityLogger.LogAction($"Task added: '{taskDesc}' (Reminder set for {reminderDate.Value.ToShortDateString()})");
                await AddBotMessage($"Task added with reminder for {reminderDate.Value.ToShortDateString()}!");
                isTaskMode = false;
                memory.TempTaskDescription = null;
                memory.LastTopic = null;
            }
            else
            {
                await AddBotMessage("I didn't understand that date format. Please try something like 'in 3 days', 'tomorrow', or a specific date.");
            }
        }

        private DateTime? ParseReminderDate(string input)
        {
            string lower = input.ToLower();

            // Check for relative dates
            if (lower.Contains("tomorrow"))
            {
                return DateTime.Now.AddDays(1);
            }
            else if (lower.Contains("in "))
            {
                // Parse "in X days/weeks/months"
                var parts = lower.Split(' ');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (int.TryParse(parts[i], out int number))
                    {
                        if (i + 1 < parts.Length)
                        {
                            if (parts[i + 1].Contains("day")) return DateTime.Now.AddDays(number);
                            if (parts[i + 1].Contains("week")) return DateTime.Now.AddDays(number * 7);
                            if (parts[i + 1].Contains("month")) return DateTime.Now.AddMonths(number);
                        }
                    }
                }
            }

            // Try parse as date
            if (DateTime.TryParse(input, out DateTime date))
            {
                return date;
            }

            return null;
        }

        private string ExtractTaskDescription(string input)
        {
            // Remove "add task" from the input
            string lower = input.ToLower();
            string result = input;

            if (lower.Contains("add task"))
            {
                result = input.Substring(lower.IndexOf("add task") + 8).Trim();
            }
            else if (lower.Contains("new task"))
            {
                result = input.Substring(lower.IndexOf("new task") + 8).Trim();
            }
            else
            {
                // Try to extract after task command
                if (lower.Contains("task"))
                {
                    int index = lower.IndexOf("task") + 4;
                    if (index < input.Length)
                    {
                        result = input.Substring(index).Trim();
                    }
                }
            }

            // Remove common prefixes
            string[] prefixes = { "to ", "for ", "about " };
            foreach (var prefix in prefixes)
            {
                if (result.ToLower().StartsWith(prefix))
                {
                    result = result.Substring(prefix.Length);
                }
            }

            return result;
        }

        private async System.Threading.Tasks.Task CompleteTask(string input)
        {
            var tasks = dbHelper.GetTasks(false);
            if (tasks.Count == 0)
            {
                await AddBotMessage("You don't have any pending tasks to complete!");
                return;
            }

            // Try to find task by number or keyword
            string taskIdentifier = ExtractTaskIdentifier(input);

            if (string.IsNullOrEmpty(taskIdentifier))
            {
                await ShowTasks();
                await AddBotMessage("Please specify which task to complete by number or title.");
                return;
            }

            var matchedTask = tasks.FirstOrDefault(t =>
                t.Id.ToString() == taskIdentifier ||
                t.Title.ToLower().Contains(taskIdentifier.ToLower()));

            if (matchedTask != null)
            {
                dbHelper.MarkTaskCompleted(matchedTask.Id);
                activityLogger.LogAction($"Task completed: '{matchedTask.Title}'");
                await AddBotMessage($"Task '{matchedTask.Title}' marked as completed! 🎉");
            }
            else
            {
                await AddBotMessage($"Could not find a task matching '{taskIdentifier}'. Please check the task number or title.");
            }
        }

        private async System.Threading.Tasks.Task DeleteTask(string input)
        {
            var tasks = dbHelper.GetTasks(false);
            if (tasks.Count == 0)
            {
                await AddBotMessage("You don't have any tasks to delete!");
                return;
            }

            string taskIdentifier = ExtractTaskIdentifier(input);

            if (string.IsNullOrEmpty(taskIdentifier))
            {
                await ShowTasks();
                await AddBotMessage("Please specify which task to delete by number or title.");
                return;
            }

            var matchedTask = tasks.FirstOrDefault(t =>
                t.Id.ToString() == taskIdentifier ||
                t.Title.ToLower().Contains(taskIdentifier.ToLower()));

            if (matchedTask != null)
            {
                dbHelper.DeleteTask(matchedTask.Id);
                activityLogger.LogAction($"Task deleted: '{matchedTask.Title}'");
                await AddBotMessage($"Task '{matchedTask.Title}' deleted successfully.");
            }
            else
            {
                await AddBotMessage($"Could not find a task matching '{taskIdentifier}'.");
            }
        }

        private string ExtractTaskIdentifier(string input)
        {
            // Try to extract number (task ID)
            var words = input.Split(' ');
            foreach (var word in words)
            {
                if (int.TryParse(word, out _))
                {
                    return word;
                }
            }

            // Try to extract after command
            string lower = input.ToLower();
            if (lower.Contains("complete") || lower.Contains("delete"))
            {
                int index = Math.Max(
                    lower.Contains("complete") ? lower.IndexOf("complete") + 8 : 0,
                    lower.Contains("delete") ? lower.IndexOf("delete") + 6 : 0
                );

                if (index < input.Length)
                {
                    return input.Substring(index).Trim();
                }
            }

            return null;
        }

        private async System.Threading.Tasks.Task ShowTasks()
        {
            var tasks = dbHelper.GetTasks(false);
            if (tasks.Count == 0)
            {
                await AddBotMessage("You don't have any pending tasks. Add one with 'Add task'!");
                return;
            }

            string message = "Your pending tasks:\n";
            for (int i = 0; i < tasks.Count; i++)
            {
                message += $"  {i + 1}. {tasks[i].DisplayText}\n";
            }
            await AddBotMessage(message);
            activityLogger.LogAction($"Viewed tasks (Total: {tasks.Count})");
        }

        private async System.Threading.Tasks.Task ProcessRegularConversation(string input)
        {
            // Check if we're in a task reminder flow
            if (isTaskMode && memory.LastTopic == "task_add")
            {
                await HandleReminderResponse(input);
                return;
            }
            else if (isTaskMode && memory.LastTopic == "task_reminder")
            {
                await HandleReminderDate(input);
                return;
            }

            // Check if we're in quiz mode
            if (isQuizMode)
            {
                await ProcessQuizAnswer(input);
                return;
            }

            // Analyze sentiment
            var sentiment = sentimentService.AnalyzeSentiment(input);

            // Get response from engine
            string response = responseEngine.GetResponse(input);

            // Check for random responses for topics
            if (string.IsNullOrEmpty(response))
            {
                string[] topics = { "password", "phishing", "malware", "browsing", "scam", "2fa", "security" };
                foreach (var topic in topics)
                {
                    if (input.ToLower().Contains(topic))
                    {
                        response = responseEngine.GetRandomResponse(topic);
                        if (!string.IsNullOrEmpty(response)) break;
                    }
                }
            }

            // Default response
            if (string.IsNullOrEmpty(response))
            {
                response = "I'm not sure I understand. Try asking about passwords, phishing, safe browsing, or managing tasks!";
            }

            // Adjust response for sentiment
            response = sentimentService.AdjustResponseForSentiment(response, sentiment, memory);

            // Check for follow-up
            if (conversationService.IsFollowUpRequest(input))
            {
                conversationService.IncrementFollowUp();
                response = $"Sure! {response}";
            }
            else
            {
                conversationService.ResetFollowUp();
            }

            // Store conversation
            conversationService.StoreConversation(input, response);
            activityLogger.LogAction($"Conversation: User asked about '{ExtractTopic(input)}'");

            await UpdateLastBotMessage(response);
        }

        private string ExtractTopic(string input)
        {
            string[] topics = { "password", "phishing", "malware", "browsing", "scam", "2fa", "security", "privacy" };
            foreach (var topic in topics)
            {
                if (input.ToLower().Contains(topic))
                    return topic;
            }
            return "general";
        }

        #region Quiz Implementation

        private async System.Threading.Tasks.Task StartQuiz()
        {
            isQuizMode = true;
            quizManager.InitializeQuiz();
            activityLogger.LogAction("Quiz started");

            await AddBotMessage("🎯 Cybersecurity Quiz Started!");
            await AddBotMessage("You'll get 10 questions. Let's see how well you know cybersecurity!");
            await AddBotMessage("Answer with the option letter (A, B, C, or D).");
            await System.Threading.Tasks.Task.Delay(500);

            await ShowNextQuestion();
        }

        private async System.Threading.Tasks.Task ShowNextQuestion()
        {
            var question = quizManager.GetNextQuestion();

            if (question == null)
            {
                await EndQuiz();
                return;
            }

            string message = $"Question {quizManager.CurrentQuestionNumber}/{quizManager.TotalQuestions}:\n";
            message += $"{question.QuestionText}\n\n";

            for (int i = 0; i < question.Options.Count; i++)
            {
                message += $"  {question.Options[i]}\n";
            }

            await AddBotMessage(message);
        }

        private async System.Threading.Tasks.Task ProcessQuizAnswer(string input)
        {
            string answer = input.ToUpper().Trim();

            if (answer.Length == 1 && answer[0] >= 'A' && answer[0] <= 'D')
            {
                bool isCorrect = quizManager.CheckAnswer(answer);

                if (isCorrect)
                {
                    await AddBotMessage("✅ Correct! Great job!");
                }
                else
                {
                    string correctAnswer = quizManager.GetCorrectAnswer();
                    await AddBotMessage($"❌ Incorrect. The correct answer was {correctAnswer}.");
                }

                // Show explanation
                string explanation = quizManager.GetCurrentExplanation();
                if (!string.IsNullOrEmpty(explanation))
                {
                    await AddBotMessage($"💡 {explanation}");
                }

                await System.Threading.Tasks.Task.Delay(500);
                await ShowNextQuestion();
            }
            else
            {
                await AddBotMessage("Please answer with A, B, C, or D.");
            }
        }

        private async System.Threading.Tasks.Task EndQuiz()
        {
            isQuizMode = false;
            int score = quizManager.Score;
            int total = quizManager.TotalQuestions;
            double percentage = (double)score / total * 100;

            string feedback;
            if (percentage >= 80)
                feedback = "🌟 Outstanding! You're a cybersecurity pro!";
            else if (percentage >= 60)
                feedback = "👍 Good job! Keep learning to become a cybersecurity expert!";
            else if (percentage >= 40)
                feedback = "📚 Not bad! Review the topics you missed to improve your knowledge.";
            else
                feedback = "💪 Keep studying! Cybersecurity is important for everyone.";

            await AddBotMessage($"🎉 Quiz Complete!");
            await AddBotMessage($"Your score: {score}/{total} ({percentage:F0}%)");
            await AddBotMessage(feedback);

            activityLogger.LogAction($"Quiz completed - Score: {score}/{total}");

            await AddBotMessage("You can try again by typing 'Start quiz' anytime!");
        }

        #endregion

        #region Activity Log

        private async System.Threading.Tasks.Task ShowActivityLog()
        {
            var logEntries = activityLogger.GetRecentLogs(10);

            if (logEntries.Count == 0)
            {
                await AddBotMessage("No activity logged yet. Start using the bot to see your activity!");
                return;
            }

            string message = "📋 Here's a summary of recent actions:\n\n";
            for (int i = 0; i < logEntries.Count; i++)
            {
                message += $"  {i + 1}. {logEntries[i]}\n";
            }

            await AddBotMessage(message);
        }

        #endregion

        #region UI Methods

        private void AddUserMessage(string message)
        {
            Dispatcher.Invoke(() =>
            {
                MessagesItemsControl.Items.Add(new ChatMessage
                {
                    Message = message,
                    IsUser = true,
                    Timestamp = DateTime.Now
                });
                ScrollToBottom();
            });
        }

        private async System.Threading.Tasks.Task AddBotMessage(string message)
        {
            await Dispatcher.InvokeAsync(() =>
            {
                MessagesItemsControl.Items.Add(new ChatMessage
                {
                    Message = message,
                    IsUser = false,
                    Timestamp = DateTime.Now
                });
                ScrollToBottom();
            });
        }

        private async System.Threading.Tasks.Task UpdateLastBotMessage(string newMessage)
        {
            await Dispatcher.InvokeAsync(() =>
            {
                if (MessagesItemsControl.Items.Count > 0)
                {
                    var lastItem = MessagesItemsControl.Items[^1];
                    if (lastItem is ChatMessage msg && !msg.IsUser)
                    {
                        msg.Message = newMessage;
                        MessagesItemsControl.Items.RemoveAt(MessagesItemsControl.Items.Count - 1);
                        MessagesItemsControl.Items.Add(msg);
                    }
                }
                ScrollToBottom();
            });
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer?.ScrollToEnd();
        }

        #endregion
    }
}