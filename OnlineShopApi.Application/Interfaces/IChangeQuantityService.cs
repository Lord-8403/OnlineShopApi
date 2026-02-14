using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IChangeQuantityService
    {
        GenericResultDto ChangeQuantity(ChangeQuantityInputDto input);
    }
}
