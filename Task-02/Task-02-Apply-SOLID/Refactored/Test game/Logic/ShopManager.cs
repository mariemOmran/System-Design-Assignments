using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Logic
{
    internal class ShopManager: IShopManager
    {
        IPersonManager personManager = new PersonManager();
        
        public  void BuyItem(Person person, ItemsShop itemSelected ,int ShopItemCount)
        {
            if (person.goldAmount >= itemSelected.ItemPrice)
            {
                if (person.InventorySpace < person.MaxInventorySpace)
                {
                    this.personManager.AddItem(person, itemSelected);
                    person.goldAmount = person.goldAmount - itemSelected.ItemPrice;

                    //for (int i = person.SelectedShop; i < ShopItemCount; i++)
                    //{
                    //    person.ItemsIShop[i] = person.ItemsIShop[i + 1];
                    //}
                    ShopItemCount--;
                    if (person.SelectedShop > ShopItemCount - 1)
                    {
                        person.SelectedShop = ShopItemCount - 1;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You can't buy this item because inventory is full.");
                    System.Threading.Thread.Sleep(400);
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You don't have enough money");
                System.Threading.Thread.Sleep(400);
                Console.ForegroundColor = ConsoleColor.Gray;
            }
        }
        


    }
}
