using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Queries.GetChildren;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetChildrenCategoryService
    {
        public GenericResultDto<List<GetChildrenCategoryDto>> GetChildren(GetChildrenCategoryInputDto model);
    }
}
