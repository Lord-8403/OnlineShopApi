using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CartServices.Queries.GetOrderItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetOrderItemsService
    {
        public GenericResultDto<List<GetOrderItemsDto>> Get(GetOrderItemsInputDto input);
    }
}
