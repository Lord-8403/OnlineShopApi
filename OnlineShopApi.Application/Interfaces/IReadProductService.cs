using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadProductService
    {
        ReadProductOutputDto ReadAll (ReadProductInputDto input);
    }
}
