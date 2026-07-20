using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CartServices.Commands.UpdateOrderStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IUpdateOrderStatusService
    {
        public GenericResultDto UpdateOrderStatus(UpdateOrderStatusInputDto model);
    }
}
