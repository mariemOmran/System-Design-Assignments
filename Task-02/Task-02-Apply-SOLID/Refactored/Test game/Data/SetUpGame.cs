using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Data
{
    internal class SetUpGame
    {
        public static string GameVer = "0.0.2";
        public static string GameName = "Rolling dice RPG";
        public static void SetUp()
        {
            var person = new Person();
            Console.Title = GameName + " " + GameVer;
            Console.WriteLine("Welcome to the " + GameName);
            System.Threading.Thread.Sleep(2000);
            Console.Clear();
            person.MaxInventorySpace = 10;
           
            
        }

    }
}
