using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CartServices.Queries.ReadAllOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadAllOrdersService
    {
        public GenericResultDto<List<ReadAllOrdersDto>> Orders(ReadAllOrdersInputDto filter);
    }
}
