using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Auth.Me;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IMe
    {
        public GenericResultDto<UserDto> AuthMe(string id);
    }
}
