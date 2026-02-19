using OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadUserCartService
    {
        ReadUserCartOutputDto ReadUserCart(ReadUserCartInputDto id);
    }
}
