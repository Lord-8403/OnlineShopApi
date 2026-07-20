using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Queries.GetHomePage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetHomePageService
    {
        public GenericResultDto<GetHomePageOutputDto> GetProducts(GetHomePageInputDto filter);
    }
}
