using OnlineShop.Common.GenericDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetRefreshToken
    {
        public AuthenticationResultDto GetRefresh(string userId);
    }
}
