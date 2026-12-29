using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Logic
{
    internal interface IPersonManager
    {
        void AddItem(Person person, ItemsShop item);
        void RemoveItem(Person Peep, ItemsShop item)
    }
}
