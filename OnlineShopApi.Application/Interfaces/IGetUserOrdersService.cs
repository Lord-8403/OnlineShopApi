using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CartServices.Queries.GetPayStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetUserOrdersService
    {
        public GenericResultDto<List<GetUserOrdersDto>> Get(GetUserOrdersInputDto input);
    }
}
