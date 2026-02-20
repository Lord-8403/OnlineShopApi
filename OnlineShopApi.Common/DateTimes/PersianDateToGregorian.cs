using OnlineShop.Common.GenericDtos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.DateTimes
{
    public static class PersianDateToGregorian
    {
        private static string ToEnglishDigit(this string input)
        {
            Dictionary<string, string> ReplaceDictionary = new Dictionary<string, string>
            {
                ["۰"] = "0",
                ["۱"] = "1",
                ["۲"] = "2",
                ["۳"] = "3",
                ["۴"] = "4",
                ["۵"] = "5",
                ["۶"] = "6",
                ["۷"] = "7",
                ["۸"] = "8",
                ["۹"] = "9",
                ["-"] = "/",
                [":"] = "/",
                ["."] = "/",
                [" "] = "/",
            };
            return ReplaceDictionary.Aggregate(input, (current, item) => current.Replace(item.Key, item.Value));
        }

        private static List<string> ToSplitedString(this string input)
        {
            var stringList = input.ToEnglishDigit().Split("/").ToList();

            stringList.RemoveAll(item => string.IsNullOrWhiteSpace(item) == true);

            return stringList;
        }

        public static GenericResultDto<DateTime> ToGregorainDateTime(this string? input)
        {
            var OperationResult = new GenericResultDto<DateTime>();

            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    return OperationResult.OperationFailed();
                }

                var ConvertStrings = input.ToSplitedString();

                if (ConvertStrings.Count != 6)
                {
                    return OperationResult.OperationFailed();
                }

                foreach (var item in ConvertStrings)
                {
                    if (item.All(char.IsDigit) == false)
                    {
                        return OperationResult.OperationFailed();
                    }
                }

                var Year = Convert.ToInt32(ConvertStrings[0]);
                var Month = Convert.ToInt32(ConvertStrings[1]);
                var Day = Convert.ToInt32(ConvertStrings[2]);
                var Hour = Convert.ToInt32(ConvertStrings[3]);
                var Min = Convert.ToInt32(ConvertStrings[4]);
                var Sec = Convert.ToInt32(ConvertStrings[5]);

                DateTime ResultDateTime = new DateTime(Year, Month, Day, Hour, Min, Sec, new PersianCalendar());

                return OperationResult.OperationSuccessful(ResultDateTime);
            }
            catch
            {
                return OperationResult.OperationFailed();
            }
        }

        public static GenericResultDto<DateTime> ToGregorianDate(this string? input)
        {
            var OperationResult = new GenericResultDto<DateTime>();

            try
            {

                if (string.IsNullOrWhiteSpace(input))
                {
                    return OperationResult.OperationFailed();
                }

                var ConvertStrings = input.ToSplitedString();

                if (ConvertStrings.Count != 3)
                {
                    return OperationResult.OperationFailed();
                }

                foreach (var item in ConvertStrings)
                {
                    if (!item.All(char.IsDigit))
                    {
                        return OperationResult.OperationFailed();
                    }
                }

                var Year = Convert.ToInt32(ConvertStrings[0]);
                var Month = Convert.ToInt32(ConvertStrings[1]);
                var Day = Convert.ToInt32(ConvertStrings[2]);

                DateTime ResultDateTime = new DateTime(Year, Month, Day, new PersianCalendar());

                return OperationResult.OperationSuccessful(ResultDateTime);
            }
            catch
            {
                return OperationResult.OperationFailed();
            }
        }

        public static GenericResultDto<DateTime> ToGregorianDateTime(this string? input)
        {
            var result = new GenericResultDto<DateTime>();

            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return result.OperationFailed("Input is empty");

                var parts = input.ToSplitedString();

                if (parts.Count < 3)
                    return result.OperationFailed("Invalid date format");

                foreach (var p in parts)
                    if (!p.All(char.IsDigit))
                        return result.OperationFailed("Invalid numeric format");

                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                int hour = parts.Count > 3 ? int.Parse(parts[3]) : 0;
                int min = parts.Count > 4 ? int.Parse(parts[4]) : 0;
                int sec = parts.Count > 5 ? int.Parse(parts[5]) : 0;

                DateTime date;

                if (year > 1500) 
                {
                    date = new DateTime(year, month, day, hour, min, sec);
                }
                else 
                {
                    var pc = new PersianCalendar();
                    date = new DateTime(year, month, day, hour, min, sec, pc);
                }

                return result.OperationSuccessful(date);
            }
            catch (Exception ex)
            {
                return result.OperationFailed("Conversion failed: " + ex.Message);
            }
        }
    }
}
