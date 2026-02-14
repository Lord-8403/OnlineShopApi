using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Auth.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ILoginUserService
    {
        public AuthenticationResultDto Login(LoginInputDto model);
    }
}
