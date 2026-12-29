using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.characters
{
    // here i applay single responsibiltiy
    public struct Person
    {
        public string Name;

        public int HitPoints,//healthy points
            maxHitPoints; // max healthy points
        public int defPoints,//defince points 
            intPoints,//intillegence points
            attackPoints; //strong attack points 
        public int accPoints;
        public int upgPoints;
        public int goldAmount; // to buy new ecupments 
        public double xpAmount;//current experience amount
        public int Level;
        public double maxXpAmount;// experinece amount to up to the next level
        public enum ClassEnum = ClassEnum.Warrior;
       
        public int EqualDices;//بتحدد هل النردتين طلعوا نفس الرقم أم لا. لو متساويين، اللاعب بيحصل على علاج إضافي.
        public int tilesTraveled; // عدد الخانات اللي قطعها اللاعب، وبتزيد بمجموع النردتين

        public int MimicFight;//	بتحدد هل اللاعب بيخوض معركة ضد Mimic، وهو صندوق كنز ممكن يتحول لعدو.
        public int AddHitpoints; // Healthy add when up to next level

        public int SelectedItem;//item that user uses it from its bag
        public int SelectedWear;// what i wear now ?
        public int SelectedShop;// item that user wants to buy 

        public int InventorySpace;// equpement in its bag
        public int MaxInventorySpace;// max quantity user can carry it 

        public List<InventoryItems> Items;// what i have in my bag now
        public List<PartsWearable> wearables;// what i were now

        public DicProperties dicProperties;
    }
    public enum Class {
        Warrior = 1,
        Rogue = 2,
        Monk = 3,
        Cheat = 9
    }
    public class InventoryItems //user's bag contain
    {
        public int ItemN;// like Id
        public string ItemName;
        public int ItemType;
        public int ItemPrice;
    }

    public class PartsWearable {
        public string Wearable;// the place that thing i will wear
        public int WearI;//have i some thing i wear it ?
        public string WearName;
    }
    public class ItemsShop {

        public int ItemsIShop;//ID
        public string ShopItemName;
        public int ShopItemType;
        public int ItemPrice;
    }

    public class DicProperties {
        public int firstDice;
        public int secondDice;
    }
    }
