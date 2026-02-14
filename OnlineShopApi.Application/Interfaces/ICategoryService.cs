using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ICategoryService
    {
        GenericResultDto CreateCategory(CreateCategoryInputDto input);
    }
}
