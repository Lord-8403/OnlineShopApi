using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Commands.SetSubset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ISetSubsetCategoryService
    {
        public GenericResultDto SetSub(SetSubsetCategoryInputDto model);
    }
}
