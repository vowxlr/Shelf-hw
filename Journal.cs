using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class Journal<T> where T : IJournalEntry
    {
        private static List<T> journal = new List<T>();
        public void Add(T entry)
        {
            journal.Add(entry);
        }
        public void Load(List<T> events)
        {
            journal.AddRange(events);
        }
        public void SaveToFile(string fileName)
        {
            string filePath = SaveSystem.GetFilePath(fileName);

            List<string> fileLines = new List<string>();
            for (int i = 0; i < journal.Count; i++)
            {
                fileLines.Add(journal[i].ToLogLine());
            }
            string allText = string.Join(Environment.NewLine, fileLines);
            File.WriteAllText(filePath, allText);
        }
        public void GetAll(string journalName)
        {
            Console.WriteLine($"--- Журнал: {journalName} ---");
            for(int i = 0; i < journal.Count; i++)
            {
                Console.WriteLine(journal[i].ToScreenLine());
            }
        }
    }
}
