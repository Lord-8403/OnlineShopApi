using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Queries.GetParent
{
    public class GetParentCategoryService : IGetParentCategoryService
    {
        private readonly IMainContext _mainContext;
        public GetParentCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<GetParentCategoryDto>> GetParent()
        {
            var result = new GenericResultDto<List<GetParentCategoryDto>>();

            var parents = _mainContext.Categories.Where(p => p.ParentId == null).AsQueryable();

            var query = parents.Select(l => new GetParentCategoryDto
            {
                ParentId = l.ParentId,
                ParentName = l.Name
            }).ToList();

            return result.OperationSuccessful(query);
        }
    }

    public class GetParentCategoryDto
    {
        public string ParentId { get; set; }
        public string ParentName { get; set; }
    }
}
