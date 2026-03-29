using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal static class SaveSystem
    {
        private static string DirectoryName = "saveDirectory";
        public static string GetFilePath(string FileName)
        {
            string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), DirectoryName);
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);
            return Path.Combine(directoryPath, FileName);
        }
        public static string LoadJournal(string FileName)
        {
            string filePath = GetFilePath(FileName);
            if (!File.Exists(filePath))
                return "";
            string content = File.ReadAllText(filePath);
            return content;
        }
    }
}
