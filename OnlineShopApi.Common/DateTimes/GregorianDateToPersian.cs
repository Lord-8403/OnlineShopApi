using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.DateTimes
{
    public class GregorianDateToPersian : IGregorianDateToPersian
    {
        public string ToPersianDateTime(DateTime DT)
        {
            try
            {
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(DT).ToString("0000");
                string Month = PC.GetMonth(DT).ToString("00");
                string Day = PC.GetDayOfMonth(DT).ToString("00");
                string Hour = PC.GetHour(DT).ToString("00");
                string Minute = PC.GetMinute(DT).ToString("00");
                string Second = PC.GetSecond(DT).ToString("00");

                var result = $"{Hour}:{Minute}:{Second} - {Year}/{Month}/{Day}";
                return result;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string ToPersianDate(DateTime DT)
        {
            try
            {
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(DT).ToString("0000");
                string Month = PC.GetMonth(DT).ToString("00");
                string Day = PC.GetDayOfMonth(DT).ToString("00");

                var result = $"{Year}/{Month}/{Day}";
                return result;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string ToPersianTime(DateTime DT)
        {
            try
            {
                PersianCalendar PC = new PersianCalendar();

                string Hour = PC.GetHour(DT).ToString("00");
                string Minute = PC.GetMinute(DT).ToString("00");
                string Second = PC.GetSecond(DT).ToString("00");

                var result = $"{Hour}:{Minute}:{Second}";
                return result;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
