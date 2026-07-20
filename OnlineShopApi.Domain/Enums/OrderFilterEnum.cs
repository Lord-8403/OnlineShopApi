using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Enums
{
    public enum OrderFilterEnum
    {
        CreationTime,
        TopScore,
        LowScore,
        HighPrice,
        LowPrice,
        TopSell,
        Discount
    }
}
