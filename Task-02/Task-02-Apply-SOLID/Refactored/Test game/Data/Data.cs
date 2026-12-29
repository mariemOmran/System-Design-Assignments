using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Data
{
    internal static class Data
    {
        public static Dictionary<int, ItemsShop> ItemsInShop = new Dictionary<int, ItemsShop>
        {
                { 1, new ItemsShop { ShopItemName = "Healing Potion" } },
                { 2, new ItemsShop { ShopItemName = "Book of INT" } },
                { 3, new ItemsShop { ShopItemName = "Wooden Cap" } },
                { 4, new ItemsShop { ShopItemName = "Wooden Trunk" } },
                { 5, new ItemsShop { ShopItemName = "Wooden Legs" } },
                { 6, new ItemsShop { ShopItemName = "Wooden Shield" } },
                { 7, new ItemsShop { ShopItemName = "Wooden Sword" } }
        };

    }
}
