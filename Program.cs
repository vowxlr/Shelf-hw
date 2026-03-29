using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _250326_hw
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string FileNameplacedJournal = "placed.log";
            string FileNametakenJournal = "taken.log";
            string FileNamemovedJournal = "moved.log";
            string FileNamefailedJournal = "failed.log";

            string FileNameshelf_ASaveHelper = "Shelf_A.log";
            string FileNameshelf_BSaveHelper = "Shelf_B.log";

            Journal<PlacedEvent> placedJournal = new Journal<PlacedEvent>();
            Journal<TakenEvent> takenJournal = new Journal<TakenEvent>();
            Journal<MovedEvent> movedJournal = new Journal<MovedEvent>();
            Journal<FailedAttemptEvent> failedJournal = new Journal<FailedAttemptEvent>();

            string[] shelf_A = new string[5];
            string[] shelf_B = new string[5];
            Shelf Shelf_A = new Shelf("A", shelf_A);
            Shelf Shelf_B = new Shelf("B", shelf_B);

            string[] shelf_AForSave = new string[5];
            string[] shelf_BForSave = new string[5];
            ShelfSaveHelper shelf_ASaveHelper = new ShelfSaveHelper(Shelf_A.ShelfName, shelf_AForSave);
            ShelfSaveHelper shelf_BSaveHelper = new ShelfSaveHelper(Shelf_B.ShelfName, shelf_BForSave);

            placedJournal.Load(PlacedEvent.FromLogLine(FileNameplacedJournal));
            takenJournal.Load(TakenEvent.FromLogLine(FileNametakenJournal));
            movedJournal.Load(MovedEvent.FromLogLine(FileNamemovedJournal));
            failedJournal.Load(FailedAttemptEvent.FromLogLine(FileNamefailedJournal));

            shelf_ASaveHelper.LoadProgressFromFile(FileNameshelf_ASaveHelper);
            Shelf_A.LoadProgress(shelf_ASaveHelper.Journal);
            shelf_BSaveHelper.LoadProgressFromFile(FileNameshelf_BSaveHelper);
            Shelf_B.LoadProgress(shelf_BSaveHelper.Journal);

            bool flag = true;
            while (flag)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine("Содержимое полки А:");
                Console.WriteLine(Shelf_A.Show());
                Console.WriteLine("Содержимое полки B:");
                Console.WriteLine(Shelf_B.Show());
                Console.WriteLine("---------------------");
                Console.WriteLine("#Выберите действие:");
                Console.WriteLine("1) Положить товар");
                Console.WriteLine("2) Забрать товар");
                Console.WriteLine("3) Перенести товар");
                Console.WriteLine("4) Показать журналы");
                Console.WriteLine("5) Выход");
                Console.WriteLine("---------------------");
                int userChoice = UserChoice();
                switch (userChoice)
                {
                    case 1:
                        {
                            string itemName = MakeItem();
                            string shelfName = IsShelf();

                            if(string.Equals(shelfName, Shelf_A.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slot = IsOpenSlot(Shelf_A);
                                if(Shelf_A.Add(slot, itemName, failedJournal) == true)
                                {
                                    PlacedEvent placedivent = new PlacedEvent(shelfName, slot, itemName);
                                    placedJournal.Add(placedivent);
                                }
                            }
                            if (string.Equals(shelfName, Shelf_B.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slot = IsOpenSlot(Shelf_B);
                                if(Shelf_B.Add(slot, itemName, failedJournal) == true)
                                {
                                    PlacedEvent placedivent = new PlacedEvent(shelfName, slot, itemName);
                                    placedJournal.Add(placedivent);
                                }
                            }

                            break;
                        }
                    case 2:
                        {
                            string shelfName = IsShelf();

                            if (string.Equals(shelfName, Shelf_A.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slot = IsCloseSlot(Shelf_A);
                                string itemName = Shelf_A.ListShelf[slot];
                                if(Shelf_A.Remove(slot, failedJournal) == true)
                                {
                                    TakenEvent takenivent = new TakenEvent(shelfName, slot, itemName);
                                    takenJournal.Add(takenivent);
                                }
                            }
                            if (string.Equals(shelfName, Shelf_B.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slot = IsCloseSlot(Shelf_B);
                                string itemName = Shelf_B.ListShelf[slot];
                                if(Shelf_B.Remove(slot, failedJournal) == true)
                                {
                                    TakenEvent takenivent = new TakenEvent(shelfName, slot, itemName);
                                    takenJournal.Add(takenivent);
                                }
                            }

                            break;
                        }
                    case 3:
                        {
                            string shelfNameFrom = IsShelf();
                            string itemName;

                            if (string.Equals(shelfNameFrom, Shelf_A.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slotFrom = IsCloseSlot(Shelf_A);
                                if (Shelf_A.ListShelf[slotFrom] == null)
                                {
                                    Console.WriteLine("Слот пустой.");
                                    FailedAttemptEvent failedattemptevent = new FailedAttemptEvent("Перемещение", "Попытка перенести несуществующий предмет");
                                    failedJournal.Add(failedattemptevent);
                                    break;
                                }
                                itemName = Shelf_A.ListShelf[slotFrom];

                                string shelfNameTo = IsShelf();
                                if (string.Equals(shelfNameTo, Shelf_A.ShelfName, StringComparison.OrdinalIgnoreCase))
                                {
                                    int slotTo = IsOpenSlot(Shelf_A);
                                    if (Shelf_A.Add(slotTo, itemName, failedJournal) == true)
                                    {
                                        Shelf_A.Remove(slotFrom, failedJournal);

                                        MovedEvent movedevent = new MovedEvent(shelfNameFrom, shelfNameTo, slotFrom, slotTo, itemName);
                                        movedJournal.Add(movedevent);
                                    }
                                }
                                if (string.Equals(shelfNameTo, Shelf_B.ShelfName, StringComparison.OrdinalIgnoreCase) && itemName != "")
                                {
                                    int slotTo = IsOpenSlot(Shelf_B);
                                    if (Shelf_B.Add(slotTo, itemName, failedJournal) == true)
                                    {
                                        Shelf_A.Remove(slotFrom, failedJournal);

                                        MovedEvent movedevent = new MovedEvent(shelfNameFrom, shelfNameTo, slotFrom, slotTo, itemName);
                                        movedJournal.Add(movedevent);
                                    }
                                }
                            }
                            if (string.Equals(shelfNameFrom, Shelf_B.ShelfName, StringComparison.OrdinalIgnoreCase))
                            {
                                int slotFrom = IsCloseSlot(Shelf_B);
                                itemName = Shelf_B.ListShelf[slotFrom];

                                string shelfNameTo = IsShelf();

                                if (string.Equals(shelfNameTo, Shelf_A.ShelfName, StringComparison.OrdinalIgnoreCase))
                                {
                                    int slotTo = IsOpenSlot(Shelf_A);
                                    if(Shelf_A.Add(slotTo, itemName, failedJournal) == true)
                                    {
                                        Shelf_B.Remove(slotFrom, failedJournal);

                                        MovedEvent movedevent = new MovedEvent(shelfNameFrom, shelfNameTo, slotFrom, slotTo, itemName);
                                        movedJournal.Add(movedevent);
                                    }
                                }
                                if (string.Equals(shelfNameTo, Shelf_B.ShelfName, StringComparison.OrdinalIgnoreCase))
                                {
                                    int slotTo = IsOpenSlot(Shelf_B);
                                    if(Shelf_B.Add(slotTo, itemName, failedJournal) == true)
                                    {
                                        Shelf_B.Remove(slotFrom, failedJournal);

                                        MovedEvent movedevent = new MovedEvent(shelfNameFrom, shelfNameTo, slotFrom, slotTo, itemName);
                                        movedJournal.Add(movedevent);
                                    }
                                }
                            }
                            break;
                        }
                    case 4:
                        {
                            placedJournal.GetAll("Размещение");
                            takenJournal.GetAll("Изъятие");
                            movedJournal.GetAll("Перемещение");
                            failedJournal.GetAll("Ошибки");
                            break;
                        }
                    case 5:
                        {
                            placedJournal.SaveToFile(FileNameplacedJournal);
                            takenJournal.SaveToFile(FileNametakenJournal);
                            movedJournal.SaveToFile(FileNamemovedJournal);
                            failedJournal.SaveToFile(FileNamefailedJournal);

                            shelf_ASaveHelper.SaveToFile(FileNameshelf_ASaveHelper, Shelf_A.ListShelf);
                            shelf_BSaveHelper.SaveToFile(FileNameshelf_BSaveHelper, Shelf_B.ListShelf);

                            flag = false;
                            break;
                        }

                }
            }
        }
        static string MakeItem()
        {
            Console.WriteLine("Напишите название товара:");
            return Console.ReadLine().Trim();
        }
        static string IsShelf()
        {
            while(true)
            {
                Console.WriteLine("Выберите полку (A или B (на англ раскладке)): ");
                string shelfName = Console.ReadLine().Trim();
                if(string.Equals(shelfName, "A", StringComparison.OrdinalIgnoreCase) || string.Equals(shelfName, "B", StringComparison.OrdinalIgnoreCase))
                {
                    return shelfName;
                }
                else
                {
                    Console.WriteLine("Такой полки нет. Повторите ввод.");
                }
            }
        }
        static int IsOpenSlot(Shelf shelf)
        {
            while(true)
            {
                Console.WriteLine("Выберите слот полки: ");
                string slot = Console.ReadLine().Trim();
                if((int.TryParse(slot, out int trySlot)) && (int.Parse(slot) -1 >= 0) && (int.Parse(slot) - 1 <= shelf.sheilfLeight))
                {
                    return (trySlot - 1);
                }
                else
                {
                    Console.WriteLine("Такого слота нет. Повторите ввод.");
                }
            }

        }
        static int IsCloseSlot(Shelf shelf)
        {
            while (true)
            {
                Console.WriteLine("Выберите слот полки: ");
                string slot = Console.ReadLine().Trim();
                if ((int.TryParse(slot, out int trySlot)) && (int.Parse(slot) -1 >= 0) && (int.Parse(slot) -1 <= shelf.sheilfLeight))
                {
                    return (trySlot - 1);
                }
                else
                {
                    Console.WriteLine("Такого слота нет. Повторите ввод.");
                }
            }

        }
        public static int UserChoice()
        {
            while (true)
            {
                string n = Console.ReadLine().Trim();
                if (int.TryParse(n, out int newn) && (1 <= int.Parse(n)) && (int.Parse(n) <= 5))
                {
                    return newn;
                }
                else
                {
                    Console.WriteLine("Такого варианта действия нет. Повторите ввод.");
                }
            }
        }
    }
}
