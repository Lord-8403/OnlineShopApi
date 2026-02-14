using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Auth.LogoutService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ILogoutService
    {
        public GenericResultDto Logout(LogoutInputDto model);
    }
}
