// Services/ActivityLogger.cs
using System;
using System.Collections.Generic;

namespace CybersecurityChatbotWPF.Services
{
    public class ActivityLogger
    {
        private List<string> activityLog;
        private const int MaxLogEntries = 50;

        public ActivityLogger()
        {
            activityLog = new List<string>();
        }

        public void LogAction(string action)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {action}";
            activityLog.Add(logEntry);

            // Keep log manageable
            if (activityLog.Count > MaxLogEntries)
            {
                activityLog.RemoveAt(0);
            }
        }

        public List<string> GetRecentLogs(int count = 10)
        {
            if (activityLog.Count == 0)
                return new List<string>();

            int startIndex = Math.Max(0, activityLog.Count - count);
            return activityLog.GetRange(startIndex, activityLog.Count - startIndex);
        }

        public List<string> GetAllLogs()
        {
            return new List<string>(activityLog);
        }

        public void ClearLogs()
        {
            activityLog.Clear();
        }
    }
}