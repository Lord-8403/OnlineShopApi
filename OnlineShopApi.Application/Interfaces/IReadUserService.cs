using OnlineShopApi.Application.Services.UserServices.Queries.Read;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadUserService
    {
        ReadUserOutputDto ReadUser(ReadUserInputDto input);
    }
}
