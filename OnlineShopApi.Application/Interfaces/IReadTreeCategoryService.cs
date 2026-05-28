using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Queries.ReadTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadTreeCategoryService
    {
        public GenericResultDto<List<CategoryTreeDto>> GetCategoryTree();
    }
}
