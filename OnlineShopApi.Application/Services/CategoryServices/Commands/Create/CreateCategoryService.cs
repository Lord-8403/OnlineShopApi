using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.Create
{
    public class CreateCategoryService : ICategoryService
    {
        private readonly IMainContext _mainContext;
        public CreateCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto CreateCategory(CreateCategoryInputDto input)
        {
            var operationResult = new GenericResultDto();

            var category = _mainContext.Categories.SingleOrDefault(n => n.Name == input.Name);

            if(category is not null)
            {
                return operationResult.OperationFailed("This category is already exist.");
            }

            var newCategory = new Category
            {
                Name = input.Name,
                ParentId = !string.IsNullOrWhiteSpace(input.ParentId) ? input.ParentId : null,
                Description = !string.IsNullOrWhiteSpace(input.Description) ? input.Description : null
            };

            _mainContext.Categories.Add(newCategory);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("دسته بندی جدید اضافه شد.");
        }
    }
}
