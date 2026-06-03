using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Queries.ReadAll
{
    public class ReadCategoryService : IReadCategoryService
    {
        private readonly IMainContext _mainContext;
        public ReadCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<ReadCategoryDto>> RaedCategories()
        {
            var result = new GenericResultDto<List<ReadCategoryDto>>();

            var categories = _mainContext.Categories.AsQueryable().ToList();

            if (!categories.Any())
            {
                return result.OperationFailed("هیچ دسته بندی پیدا نشد");
            }

            var categoryDtos = categories.Select(c => new ReadCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ParentId = c.ParentId,
                Description = c.Description,
                AssetId = c.AssetId,
                IsDeleted = c.IsDeleted
            }).ToList();

            return result.OperationSuccessful(categoryDtos);
        }
    }

    public class ReadCategoryDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? ParentId { get; set; }
        public string? Description { get; set; }
        public string AssetId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
