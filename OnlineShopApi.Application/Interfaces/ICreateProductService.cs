using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Commands.Create;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ICreateProductService
    {
        GenericResultDto CreateProduct(CreateProductInputDto input);
    }
}
