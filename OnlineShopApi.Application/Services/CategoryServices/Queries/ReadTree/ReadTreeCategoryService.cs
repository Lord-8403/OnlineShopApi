using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShopApi.Application.Services.CategoryServices.Queries.ReadTree
{
    public class ReadTreeCategoryService : IReadTreeCategoryService
    {
        private readonly IMainContext _mainContext;

        public ReadTreeCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<CategoryTreeDto>> GetCategoryTree()
        {
            var result = new GenericResultDto<List<CategoryTreeDto>>();

            var allCategories = _mainContext.Categories
                .Where(c => !c.IsDeleted)
                .ToList();

            if (!allCategories.Any())
            {
                return result.OperationFailed("هیچ دسته‌بندی یافت نشد");
            }

            var tree = BuildTree(allCategories, "");

            return result.OperationSuccessful(tree);
        }

        private List<CategoryTreeDto> BuildTree(List<Category> allCategories, string parentId)
        {
            return allCategories
                .Where(c => c.ParentId == parentId)  
                .Select(c => new CategoryTreeDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ParentId = string.IsNullOrEmpty(c.ParentId) ? null : c.ParentId,
                    Children = BuildTree(allCategories, c.Id)
                })
                .ToList();
        }
    }

    public class CategoryTreeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string? ParentId { get; set; }
        public string? Description { get; set; }
        public List<CategoryTreeDto> Children { get; set; } = new List<CategoryTreeDto>();
    }
}