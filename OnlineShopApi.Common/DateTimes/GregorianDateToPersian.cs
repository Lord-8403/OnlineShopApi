using System;
using System.Globalization;

namespace OnlineShopApi.Common.DateTimes
{
    public class GregorianDateToPersian : IGregorianDateToPersian
    {
        private static DateTime ConvertToTehranTime(DateTime DT)
        {
            var tehranZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
            DateTime utcDT = DT.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(DT, DateTimeKind.Utc)
                : DT;
            return TimeZoneInfo.ConvertTimeFromUtc(utcDT.ToUniversalTime(), tehranZone);
        }

        public string ToPersianDateTime(DateTime DT)
        {
            try
            {
                DateTime localDT = ConvertToTehranTime(DT);
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(localDT).ToString("0000");
                string Month = PC.GetMonth(localDT).ToString("00");
                string Day = PC.GetDayOfMonth(localDT).ToString("00");
                string Hour = PC.GetHour(localDT).ToString("00");
                string Minute = PC.GetMinute(localDT).ToString("00");
                string Second = PC.GetSecond(localDT).ToString("00");

                return $"{Hour}:{Minute}:{Second} - {Year}/{Month}/{Day}";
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
                DateTime localDT = ConvertToTehranTime(DT);
                PersianCalendar PC = new PersianCalendar();

                string Year = PC.GetYear(localDT).ToString("0000");
                string Month = PC.GetMonth(localDT).ToString("00");
                string Day = PC.GetDayOfMonth(localDT).ToString("00");

                return $"{Year}/{Month}/{Day}";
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
                DateTime localDT = ConvertToTehranTime(DT);
                PersianCalendar PC = new PersianCalendar();

                string Hour = PC.GetHour(localDT).ToString("00");
                string Minute = PC.GetMinute(localDT).ToString("00");
                string Second = PC.GetSecond(localDT).ToString("00");

                return $"{Hour}:{Minute}:{Second}";
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}