using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Queries.ReadAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadCategoryService
    {
        public GenericResultDto<List<ReadCategoryDto>> RaedCategories();
    }
}
