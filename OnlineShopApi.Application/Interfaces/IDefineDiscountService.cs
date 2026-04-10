using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IDefineDiscountService
    {
        public GenericResultDto Define(DefineDiscountInputDto model);
    }
}
