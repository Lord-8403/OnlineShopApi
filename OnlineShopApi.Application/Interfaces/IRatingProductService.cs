using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Commands.Rate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRatingProductService
    {
        public GenericResultDto Rating(RatingProductInputDto model);
    }
}
