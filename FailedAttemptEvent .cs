using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class FailedAttemptEvent : IJournalEntry
    {
        private string action;
        private string reason;
        public FailedAttemptEvent(string action, string reason)
        {
            this.action = action;
            this.reason = reason;
        }
        public string ToLogLine()
        {
            return $"Ошибка: {action} | Причина: {reason}";
        }
        public string ToScreenLine()
        {
            return $"Ошибка при действии '{action}' по причине '{reason}'";
        }
        public static List<FailedAttemptEvent> FromLogLine(string fileNameForSave)
        {
            string line = SaveSystem.LoadJournal(fileNameForSave);
            string[] lines = line.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            List<FailedAttemptEvent> events = new List<FailedAttemptEvent>();
            if (line == "")
            {
                return events;
            }

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                List<string[]> x3 = new List<string[]>();
                for (int j = 0; j < parts.Length; j++)
                {
                    parts[j] = parts[j].Trim();
                }
                for (int j = 0; j < parts.Length; j++)
                {
                    x3.Add(parts[j].Split());
                }
                FailedAttemptEvent pe = new FailedAttemptEvent(x3[0][1], x3[1][1]);
                events.Add(pe);
            }
            return events;
        }
    }
}
