using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.UserServices.Commands.Update;
using OnlineShopApi.Application.Services.UserServices.Commonds.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IUpdateUserService
    {
        GenericResultDto UpdateUser(UpdateUserInputDto model);
    }
}
