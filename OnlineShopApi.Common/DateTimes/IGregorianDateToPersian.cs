using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.DateTimes
{
    public interface IGregorianDateToPersian
    {
        string ToPersianDateTime(DateTime DT);
        string ToPersianDate(DateTime DT);
        string ToPersianTime(DateTime DT);
    }
}
