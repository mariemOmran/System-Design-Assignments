using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Logic
{
    internal class PersonManager: IPersonManager
    {
        public  void AddItem(Person Peep,ItemsShop item)
        {
            if (Peep.InventorySpace < Peep.MaxInventorySpace)
            {
                Peep.Items.Add(new InventoryItems { 
                    ItemN= RDRPG.Data.Data.ItemsInShop[item.ItemsIShop].ItemsIShop,
                    ItemName = RDRPG.Data.Data.ItemsInShop[item.ItemsIShop].ShopItemName,
                    ItemType= RDRPG.Data.Data.ItemsInShop[item.ItemsIShop].ShopItemType,
                    ItemPrice= RDRPG.Data.Data.ItemsInShop[item.ItemsIShop].ItemPrice,
                });
                Peep.InventorySpace++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Inventory is full");
                System.Threading.Thread.Sleep(400);
                Console.ForegroundColor = ConsoleColor.Gray;
            }
        }
        public void RemoveItem(Person Peep, ItemsShop item)
        {
            var itemRemoved = Peep.Items.Where(x =>
            x.ItemN == RDRPG.Data.Data.ItemsInShop[item.ItemsIShop].ItemsIShop).FirstOrDefault();
            Peep.Items.Remove(itemRemoved);
            //for (int i = Peep.SelectedItem; i < Peep.InventorySpace - 1; i++)
            //{
            //    Peep.ItemN[i] = Peep.ItemN[i + 1];
            //}
            Peep.InventorySpace--;
            if (Peep.SelectedItem > Peep.InventorySpace - 1)
            {
                Peep.SelectedItem = Peep.InventorySpace - 1;
            }
            if (Peep.SelectedItem == -1)
            {
                Peep.SelectedItem = 0;
            }
        }
        public static void SellItem(Person Peep, int selectedItem)
        {
            while (true)
            {
                var itemSell = Peep.Items.Where(x => x.ItemN == selectedItem).FirstOrDefault();
                Console.Clear();
                Console.Write($"Do you really want to sell [{itemSell.ItemName}] for");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($" {Convert.ToInt32(itemSell.ItemPrice * 0.75)}");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine($" gold pieces");
                Console.WriteLine($"----------------------------");
                Console.WriteLine("Press Enter to sell");
                Console.WriteLine("Press Escape to return to inventory");
                var k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter)
                {
                    Peep.goldAmount = Peep.goldAmount + Convert.ToInt32(itemSell.ItemPrice * 0.75);
                    var itemShop = RDRPG.Data.Data.ItemsInShop[selectedItem];
                    RemoveItem(Peep, itemShop);
                    Inventory();
                }
                if (k.Key == ConsoleKey.Escape)
                {
                    Inventory();
                }
            }
        }

    }
}
