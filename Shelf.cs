using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _250326_hw
{
    internal class Shelf
    {
        private string shelfName;
        private const int S = 5;
        private string[] shelf = new string[S];
        public string[] ListShelf {  get { return shelf; } }
        public string ShelfName { get { return shelfName; } }
        public int sheilfLeight { get { return S; } }
        public Shelf(string shelfName, string[] shelf)
        {
            this.shelfName = shelfName;
            this.shelf = shelf;

        }
        public void LoadProgress(string[] log)
        {
            for (int i = 0; i < log.Length; i++)
            {
                shelf[i] = log[i];
            }
        }
        public string Show()
        {
            return $"[{shelf[0]}]    [{shelf[1]}]    [{shelf[2]}]    [{shelf[3]}]    [{shelf[4]}]";
        }
        public bool Add(int slot, string name, Journal<FailedAttemptEvent>  failedJournal)
        {
            if(shelf[slot] == null)
            {
                shelf[slot] = name;
                Console.WriteLine("Операция выполнена: товар добавлен.");
                return true;
            }
            else
            {
                Console.WriteLine("Слот занят.");
                FailedAttemptEvent failedattemptevent = new FailedAttemptEvent("Положить", "Попытка_положить_предмет_в_занятый_слот");
                failedJournal.Add(failedattemptevent);
                return false;
                //error
            }
        }
        public bool Remove(int slot, Journal<FailedAttemptEvent> failedJournal)
        {
            if (shelf[slot] != null)
            {
                shelf[slot] = null;
                Console.WriteLine("Операция выполнена: товар убран.");
                return true;
            }
            else
            {
                Console.WriteLine("Слот пуст.");
                FailedAttemptEvent failedattemptevent = new FailedAttemptEvent("Взять", "Попытка_взять_несуществующий_предмет");
                failedJournal.Add(failedattemptevent);
                return false;
                //error
            }
        }
        public void ReadSlot(int slot)
        {
            if (shelf[slot] != null)
            {
                Console.WriteLine($"Здесь лежит {shelf[slot]}");
            }
            else
            {
                //error
            }
        }
    }
}
