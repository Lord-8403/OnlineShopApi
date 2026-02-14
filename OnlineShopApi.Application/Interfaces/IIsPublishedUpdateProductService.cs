using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IIsPublishedUpdateProductService
    {
        GenericResultDto UpdateIsPublished(IsPublishedUpdateProductInputDto isPublished);
    }
}
