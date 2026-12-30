using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RDRPG.Data;
namespace RDRPG.Logic
{
    public interface IPersonManager
    {
        void AddItem(Person person, ItemsShop item);
        void RemoveItem(Person Peep, ItemShopTypeEnum itemType);
    }
}
