using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.UserServices.Commonds.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IDeleteUserService
    {
        GenericResultDto DeleteUser(string id);
    }
}
