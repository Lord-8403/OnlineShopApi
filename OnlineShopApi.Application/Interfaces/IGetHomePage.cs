using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.HomePage.Queries.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetHomePage
    {
        public GenericResultDto<GetHomePageDto> GetHome(int topProductPage = 1,
                                                        int discountedPage = 1,
                                                        int lastItemPage = 1,
                                                        int pageSize = 10);
    }
}
