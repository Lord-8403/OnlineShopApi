using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.Generators
{
    public static class GuidGenerator
    {
        public static string GetNewGuId()
        {
            string dateTime = DateTime.Now.ToString("yyyyMMddHHmmssffff");
            string guid = Guid.NewGuid().ToString().Replace("-", "");
            return string.Concat(dateTime, guid);
        }
    }
}
