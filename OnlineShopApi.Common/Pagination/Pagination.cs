using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.Pagination
{
    public static class Pagination
    {
        public static IQueryable<T> ToPaged<T>(this IQueryable<T> Source, int PageNumber, int PageSize, out int RowsCount, out int PageStartRow)
        {
            RowsCount = Source.Count();
            PageStartRow = PageNumber * PageSize * (PageSize - 1);
            var result = Source.Skip((PageNumber - 1) * PageSize).Take(PageSize);
            return result;
        }

        public static IEnumerable<T> ToPaged<T>(this IEnumerable<T> Source, int PageNumber, int PageSize, out int RowsCount, out int PageStartRow)
        {
            RowsCount = Source.Count();
            PageStartRow = PageNumber * PageSize * (PageSize - 1);
            var result = Source.Skip((PageNumber - 1) * PageSize).Take(PageSize);
            return result;
        }
    }
}
