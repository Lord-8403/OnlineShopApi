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

    }
}
