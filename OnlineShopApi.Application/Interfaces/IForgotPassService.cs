using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Auth.ForgotPass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IForgotPassService
    {
        public GenericResultDto ForgotPass(ForgotPassInputDto model);
    }
}
