using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Queries.GetParent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetParentCategoryService
    {
        public GenericResultDto<List<GetParentCategoryDto>> GetParent();
    }
}
