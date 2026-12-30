using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Data
{
    public static class Data
    {
        public static Dictionary<int, ItemsShop> ItemsInShop = new Dictionary<int, ItemsShop>
        {
                { 1, new ItemsShop { ShopItemName = "Healing Potion",ShopItemType= ItemShopTypeEnum.HealingPotion,ItemPrice=10} },
                { 2, new ItemsShop { ShopItemName = "Book of INT",ShopItemType= ItemShopTypeEnum.BookOfINT ,ItemPrice=15} },
                { 3, new ItemsShop { ShopItemName = "Wooden Cap",ShopItemType= ItemShopTypeEnum.Woodencap,ItemPrice=20 } },
                { 4, new ItemsShop { ShopItemName = "Wooden Trunk",ShopItemType= ItemShopTypeEnum.WoodenTrunk,ItemPrice=30 } },
                { 5, new ItemsShop { ShopItemName = "Wooden Legs",ShopItemType= ItemShopTypeEnum.WoodenLegs ,ItemPrice=25} },
                { 6, new ItemsShop { ShopItemName = "Wooden Shield" ,ShopItemType= ItemShopTypeEnum.WoodenShield,ItemPrice=20} },
                { 7, new ItemsShop { ShopItemName = "Wooden Sword",ShopItemType= ItemShopTypeEnum.WoodenSword ,ItemPrice=20} }
        };
        public static Dictionary<int, string> EquipmentsDictionary = new Dictionary<int, string>
            {
                { 3, "Wooden cap" },
                { 4, "Wooden trunk" },
                {5, "Wooden legs" },
                { 6, "Wooden shield" },
                { 7, "Wooden sword" }
            };

        public static Dictionary<int, int> EquipmentsDefince = new Dictionary<int, int>
            {
                {3, 3 },
                { 4, 5 },
                {5, 4 },
                { 6, 4 },
                { 7, 4}
            };

    }
    public enum EquipeType
    {
        Woodencap = 3,
        WoodenTrunk = 4,
        WoodenLegs = 5,
        WoodenShield = 6,
        WoodenSword = 7
    }
    public enum ItemShopTypeEnum
    {
        HealingPotion = 1,
        BookOfINT = 2,
        Woodencap = 3,
        WoodenTrunk = 4,
        WoodenLegs = 5,
        WoodenShield = 6,
        WoodenSword = 7

    }
    public static class EquipmentNames
    {
        public const string HealingPotion = "Healing Potion";
        public const string BookOfINT = "Book Of INT";
        public const string WoodenCap = "Wooden cap";
        public const string WoodenTrunk = "Wooden trunk";
        public const string WoodenLegs = "Wooden legs";
        public const string WoodenShield = "Wooden shield";
        public const string WoodenSword = "Wooden sword";
    }
}
