using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class MovedEvent : IJournalEntry
    {
        private string shelfNameFrom;
        private string shelfNameTo;
        private int slotNumberFrom;
        private int slotNumberTo;
        private string itemName;
        public MovedEvent(string shelfNameFrom, string shelfNameTo, int slotNumberFrom, int slotNumberTo, string itemName)
        {
            this.shelfNameFrom = shelfNameFrom;
            this.shelfNameTo = shelfNameTo;
            this.slotNumberFrom = slotNumberFrom;
            this.slotNumberTo = slotNumberTo;
            this.itemName = itemName;
        }

        public string ToLogLine()
        {
            return $"Откуда: {shelfNameFrom}-{slotNumberFrom} | Куда: {shelfNameTo}-{slotNumberTo} | Название товара: {itemName}";
        }
        public string ToScreenLine()
        {
            return $"Вы перенесли товар {itemName} с места {shelfNameFrom} : {slotNumberFrom} на место {shelfNameTo} : {slotNumberTo}";
        }
        public static List<MovedEvent> FromLogLine(string fileNameForSave)
        {
            string line = SaveSystem.LoadJournal(fileNameForSave);
            string[] lines = line.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            List<MovedEvent> events = new List<MovedEvent>();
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
                string[] x4 = x3[0][1].Split('-');
                string[] x5 = x3[1][1].Split('-');
                MovedEvent pe = new MovedEvent(x4[0], x5[0], int.Parse(x4[1]), int.Parse(x4[1]), x3[2][2]);
                events.Add(pe);
            }
            return events;
        }
    }
}
