using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class TakenEvent : IJournalEntry
    {
        private string shelfName;
        private int slotNumber;
        private string itemName;
        public TakenEvent(string shelfName, int slotNumber, string itemName)
        {
            this.shelfName = shelfName;
            this.slotNumber = slotNumber;
            this.itemName = itemName;
        }

        public string ToLogLine()
        {
            return $"Полка: {shelfName} | Номер слота: {slotNumber} | Название товара: {itemName}";
        }
        public string ToScreenLine()
        {
            return $"Вы забрали товар {itemName} с полки {shelfName} со слота {slotNumber}";
        }
        public static List<TakenEvent> FromLogLine(string fileNameForSave)
        {
            string line = SaveSystem.LoadJournal(fileNameForSave);
            string[] lines = line.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            List<TakenEvent> events = new List<TakenEvent>();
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
                TakenEvent pe = new TakenEvent(x3[0][1], int.Parse(x3[1][2]), x3[2][2]);
                events.Add(pe);
            }
            return events;
        }
    }
}
