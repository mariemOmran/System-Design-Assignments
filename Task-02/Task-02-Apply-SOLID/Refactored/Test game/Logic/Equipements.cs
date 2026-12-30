using RDRPG.characters;
using RDRPG.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices;
namespace RDRPG.Logic
{
    public  class Equipements
    {
        public  IPersonManager personManager = new PersonManager();
         Random rnd = new Random();
        public  void WearEquipement(Person person ,EquipeType type ,int Addeddefince) {
            var wearName = Data.Data.EquipmentsDictionary[Convert.ToInt32(type)];
            if (person.wearables.Any(x => x.WearType == type)) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"You already have {wearName}");
                System.Threading.Thread.Sleep(400);
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            person.wearables.Add(new PartsWearable
            {
                WearName = wearName,
                WearType=type,
            });
            person.defPoints += Addeddefince;
            ItemShopTypeEnum itemType = (ItemShopTypeEnum)type;
            personManager.RemoveItem(person, itemType);
        }
        public void RemoveWearing(Person person, EquipeType type, int Addeddefince)
        {
            var equipeInteger = Convert.ToInt32(type);
            var wearName = Data.Data.EquipmentsDictionary[equipeInteger];
            if (person.wearables.Any(x => x.WearType == type))
            {
                person.defPoints -= Addeddefince;
                var wear = person.wearables.Where(x => x.WearType == type).First();
                person.wearables.Remove(wear);
                var itemShop = Data.Data.ItemsInShop[equipeInteger];
                personManager.AddItem(person, itemShop);
            }
        }
        public  void DisplayItems(ItemShopTypeEnum Selected, int WasInShopName )
        {
            foreach (var item in Data.Data.ItemsInShop) {
                var typeInt = (int)item.Value.ShopItemType;
                if (Selected == item.Value.ShopItemType) {
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.Write($"[{typeInt}] ");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                
                Console.Write($"{item.Value.ShopItemName}");
                if (WasInShopName == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($" [{item.Value.ItemPrice}]");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            }
            
               
        }

        public  void Inventory(Person Peep, int WasInShop, int WasInShopName)
        {
            if (Peep.tilesTraveled % 100 < 5)
            {
                WasInShop = 1;
            }
            while (true)
            {
                WasInShopName = 0;
                Console.Clear();
                Console.WriteLine($"{Peep.Name}'s inventory");
                Console.WriteLine($"Inventory space {Peep.InventorySpace}/{Peep.MaxInventorySpace}");
                if (Peep.InventorySpace > 0)
                    Console.WriteLine($"You selected [{Peep.SelectedItem + 1}] item");
                Console.WriteLine($"-----------ITEMS------------");
                if (Peep.InventorySpace == 0)
                {
                    Console.WriteLine("Empty");
                }
                else
                {
                    var selected = (ItemShopTypeEnum)Peep.SelectedItem;
                    DisplayItems(selected, WasInShopName);
                 }
                Console.WriteLine($"----------------------------");
                if (Peep.InventorySpace > 0)
                {
                    Console.WriteLine($"Press Up or Down to select item");
                    Console.WriteLine($"Press Enter to access selected item");
                    if (WasInShop == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Press S to sell selected item");
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                }
                Console.WriteLine("Press G to access gear menu");
                Console.WriteLine("Press Escape to exit.");
                var k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Escape)
                {
                    Console.Clear();
                    Game();
                }
                if (k.Key == ConsoleKey.G)
                {
                    Gear();
                }
                if (Peep.InventorySpace > 0)
                {
                    if (WasInShop == 1)
                    {
                        if (k.Key == ConsoleKey.S)
                        {
                            SellItem();
                        }
                    }
                }
                if (k.Key == ConsoleKey.UpArrow)
                {

                    if (Peep.SelectedItem > 0 && Peep.InventorySpace > 0)
                    {
                        Peep.SelectedItem--;
                    }
                    else Peep.SelectedItem = Peep.InventorySpace - 1;
                }
                if (k.Key == ConsoleKey.DownArrow)
                {
                    if (Peep.SelectedItem + 1 < Peep.InventorySpace)
                    {
                        Peep.SelectedItem++;
                    }
                    else Peep.SelectedItem = 0;
                }
                if (Peep.Class == 9)
                {
                    if (k.Key == ConsoleKey.Add)
                    {
                        itemID = rnd.Next(1, 8);
                        var itemShop = RDRPG.Data.Data.ItemsInShop[itemID];
                        personManager.AddItem(Peep, itemShop);
                    }
                }
                if (k.Key == ConsoleKey.Enter)
                {
                    if (Peep.InventorySpace > 0)
                    {
                        ISelected();
                    }
                }
            }
        }

        public void HealingPotion(Person person)
        {
            if (personExceedHealthyPoints(person)) return;
            
                person.HitPoints = person.HitPoints + 20;
                if (person.HitPoints > person.maxHitPoints)
                {
                    person.HitPoints = person.maxHitPoints;
                }
                personManager.RemoveItem(person, ItemShopTypeEnum.HealingPotion);
                Inventory();
            
        }
        public  void IntelligenceBook(Person person)
        {
            int IntGainz = rnd.Next(2, 6);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"You got {IntGainz} intelligence points.");
            System.Threading.Thread.Sleep(400);
            Console.ForegroundColor = ConsoleColor.Gray;
            person.intPoints = person.intPoints + IntGainz;

            personManager.RemoveItem(person, ItemShopTypeEnum.BookOfINT);
            Inventory();
        }

        public bool personExceedHealthyPoints(Person person) {
            if (person.HitPoints > person.maxHitPoints) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Your HP is full.");
                System.Threading.Thread.Sleep(400);
                Console.ForegroundColor = ConsoleColor.Gray;
                return true;
            }
            return false;
        }
    }

}
