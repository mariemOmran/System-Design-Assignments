using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.characters
{
    public struct Person
    {
        public int HitPoints, maxHitPoints;
        public int defPoints, intPoints, attackPoints;
        public int accPoints;
        public int upgPoints;
        public int goldAmount;
        public double xpAmount;
        public int Level;
        public double maxXpAmount;
        public int Class;
        public int firstDice;
        public int secondDice;
        public int EqualDices;
        public int tilesTraveled;
        public string className;
        public string Name;
        public int MimicFight;
        public int AddHitpoints;
        public int InventorySpace;
        public int SelectedItem;
        public int SelectedWear;
        public int SelectedShop;
        public int MaxInventorySpace;
        public List<Items> Items;
    }
    public class Items {
        public int ItemN;
        public string ItemName;
        public int ItemType;
        public string Wearable;
        public int WearI;
        public string WearName;
        public int ItemsIShop;
        public string ShopItemName;
        public int ShopItemType;
        public int ItemPrice;
    } 

}
