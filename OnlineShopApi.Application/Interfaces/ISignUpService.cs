using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Auth.SignUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ISignUpService
    {
        public GenericResultDto SignUp(SignUpInputDto input);
    }
}
