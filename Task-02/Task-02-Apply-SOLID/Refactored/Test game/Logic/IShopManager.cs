using RDRPG.characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDRPG.Logic
{
    internal interface IShopManager
    {
         void BuyItem(Person person, ItemsShop itemSelected, int ShopItemCount);
    }
}
