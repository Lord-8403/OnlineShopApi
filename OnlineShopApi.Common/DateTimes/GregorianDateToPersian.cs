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
                // قبل از تبدیل به شمسی
                DateTime localDT = DT;
             
                if (DT.Kind == DateTimeKind.Utc || (DT.Kind == DateTimeKind.Unspecified && DT.Hour >= 12))
                {
                    var tehranZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
                    localDT = TimeZoneInfo.ConvertTimeFromUtc(DT, tehranZone);
                }
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(localDT).ToString("0000");
                string Month = PC.GetMonth(localDT).ToString("00");
                string Day = PC.GetDayOfMonth(localDT).ToString("00");
                string Hour = PC.GetHour(localDT).ToString("00");
                string Minute = PC.GetMinute(localDT).ToString("00");
                string Second = PC.GetSecond(localDT).ToString("00");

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
                // قبل از تبدیل به شمسی
                DateTime localDT = DT;
                if (DT.Kind == DateTimeKind.Utc || (DT.Kind == DateTimeKind.Unspecified && DT.Hour >= 12))
                {
                    var tehranZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
                    localDT = TimeZoneInfo.ConvertTimeFromUtc(DT, tehranZone);
                }
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(localDT).ToString("0000");
                string Month = PC.GetMonth(localDT).ToString("00");
                string Day = PC.GetDayOfMonth(localDT).ToString("00");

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
                // قبل از تبدیل به شمسی
                DateTime localDT = DT;
                if (DT.Kind == DateTimeKind.Utc || (DT.Kind == DateTimeKind.Unspecified && DT.Hour >= 12))
                {
                    var tehranZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
                    localDT = TimeZoneInfo.ConvertTimeFromUtc(DT, tehranZone);
                }
                PersianCalendar PC = new PersianCalendar();

                string Hour = PC.GetHour(localDT).ToString("00");
                string Minute = PC.GetMinute(localDT).ToString("00");
                string Second = PC.GetSecond(localDT).ToString("00");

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
