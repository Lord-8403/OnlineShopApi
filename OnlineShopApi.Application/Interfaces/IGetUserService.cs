using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.UserServices.Queries.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetUserService
    {
        public GenericResultDto<GetUserDto> GetUser(GetUserInputDto input);
    }
}
