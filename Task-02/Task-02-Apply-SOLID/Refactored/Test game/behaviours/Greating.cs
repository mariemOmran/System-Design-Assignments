using RDRPG.characters;
using RDRPG.Data;
using RDRPG.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.behaviours
{
    public class Greating
    {
        public static void Gear(Person person )
        {
            person.SelectedWear = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"{person.Name}'s gear");
                Console.WriteLine($"You selected [{person.SelectedWear}]");
                Console.WriteLine($"----------------------------");
                for (int i = 0; i < 5; i++)
                {
                    var wear = (EquipeType)(person.SelectedWear);
                    if (person.SelectedWear == i)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        Console.Write($"{person.Wearable[i]}: ");
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    else Console.Write($"{person.Wearable[i]}: ");
                    if (person.WearI[i] == 0)
                    {
                        Console.WriteLine("Nothing");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{person.WearName[i]}");
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                }
                Console.WriteLine($"----------------------------");
                Console.WriteLine("Press Enter to unequip gear");
                Console.WriteLine("Press Escape to go back to Inventory");
                var k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter)
                {
                    if (person.WearI[person.SelectedWear] == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There is nothing to unequip");
                        System.Threading.Thread.Sleep(400);
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    else if (person.InventorySpace < person.MaxInventorySpace)
                    {
                        var typeEquipement = (EquipeType)(person.SelectedWear);
                        var Addeddefince = Data.Data.EquipmentsDefince[(int)(typeEquipement)];
                        equipements.RemoveWearing(person, typeEquipement, Addeddefince);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Your inventory is full");
                        System.Threading.Thread.Sleep(400);
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                }
                if (k.Key == ConsoleKey.UpArrow)
                {
                    if (person.SelectedWear > 0)
                    {
                        person.SelectedWear--;
                    }
                    else person.SelectedWear = 4;
                }
                if (k.Key == ConsoleKey.DownArrow)
                {
                    if (person.SelectedWear < 4)
                    {
                        person.SelectedWear++;
                    }
                    else person.SelectedWear = 0;
                }
                if (k.Key == ConsoleKey.Escape)
                {
                    Inventory();
                }
            }
        }

    }
}
