using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.Edit
{
    public class EditCategoryService : IEditCategoryService
    {
        private readonly IMainContext _mainContext;
        public EditCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto EditCategory(EditCategoryInputDto dto)
        {
            var result = new GenericResultDto();

            var category = _mainContext.Categories.SingleOrDefault(c => c.Id == dto.CategoryId);

            if (category is null)
            {
                return result.OperationFailed("not found");
            }

            category.Name = dto.CategoryName;

            _mainContext.Categories.Update(category);

            return result.OperationSuccessful("نام جدید ثبت شد");
        }
    }

    public class EditCategoryInputDto
    {
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
