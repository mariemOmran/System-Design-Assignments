using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Logic
{
    public class PersonPoints {
        public int healthPoints;
        public int maxHealthPoints ;
        public int AddHealthpoints ;
        public int MielsTraveling ;
        public int defincePoints ;
        public int intellegencePoints;
        public int  accPoints ;
        public int  attackPoints ;
    }
    public static class CharacterClass
    {
        public static void select(Person person, PersonPoints Points, ClassEnum Type, int wasInShop,string message) {
            person.personClass = Type;
            person.HitPoints = Points.maxHealthPoints = 50;
            person.AddHitpoints = Points.AddHealthpoints;
            person.tilesTraveled = Points.MielsTraveling;
            person.defPoints = Points.defincePoints;
            person.intPoints = Points.intellegencePoints;
            person.accPoints = Points.accPoints;
            person.attackPoints = Points.attackPoints;
            updateConsoleAfterSelectCharacter(wasInShop,message);
        }
        public static void clearPersonFromWear(Person person) { 
                person.wearables = null;
        }
        public static void updateConsoleAfterSelectCharacter(int wasInShop,string message) {
            wasInShop = 0;
            Console.Clear();
            Console.WriteLine(message);
            System.Threading.Thread.Sleep(2000);
            Console.Clear();
        }
    }
   
}
