using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.UserServices.Commands.Create;
using OnlineShopApi.Application.Services.UserServices.Commonds.Create;
using OnlineShopApi.Application.Services.UserServices.Commonds.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ICreateUserService
    {
        GenericResultDto CreateUser(CreateUserInputDto input);
    }
}
