using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class ShelfSaveHelper
    {
        private string shelfName;
        private string[] journal = new string[5];
        public string[] Journal { get { return journal; } }
        public ShelfSaveHelper(string shelfName, string[] journal)
        {
            this.shelfName = shelfName;
            this.journal = journal;
        }
        public void LoadProgressFromFile(string fileNameForSave)
        {
            string line = SaveSystem.LoadJournal(fileNameForSave);
            string[] lines = line.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for(int i  = 0; i < lines.Length; i++)
            {
                if (lines[i] == "0")
                {
                    continue;
                }
                else
                {
                    journal[i] = lines[i];
                }
            }
        }
        public void LoadInJournal(string[] shelf)
        {
            for(int i = 0; i < journal.Length; i++)
            {
                journal[i] = shelf[i];
            }
        }
        public void SaveToFile(string fileName, string[] shelf)
        {
            string filePath = SaveSystem.GetFilePath(fileName);

            LoadInJournal(shelf);

            List<string> fileLines = new List<string>();
            for (int i = 0; i < journal.Length; i++)
            {
                if(journal[i] != null)
                {
                    fileLines.Add($"{journal[i]}");
                }
                else
                {
                    fileLines.Add($"0");
                }
            }
            string allText = string.Join(Environment.NewLine, fileLines);
            File.WriteAllText(filePath, allText);
        }
    }
}
