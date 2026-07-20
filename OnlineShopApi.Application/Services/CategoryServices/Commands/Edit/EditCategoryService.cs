using Microsoft.AspNetCore.Server.IISIntegration;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

            var category = _mainContext.Categories.SingleOrDefault(c => c.Id == dto.CategoryId && !c.IsDeleted);

            if (category is null)
            {
                return result.OperationFailed("not found");
            }

            category.Name = dto.CategoryName;
            category.Description = dto.Description; 
            category.AssetId = string.IsNullOrWhiteSpace(dto.AssetId) ? null : dto.AssetId;

            _mainContext.Categories.Update(category);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("تغییر ثبت شد");
        }
    }

    public class EditCategoryInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? CategoryId { get; set; }

        [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
        [MinLength(2, ErrorMessage = "نام دسته‌بندی باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام دسته‌بندی حداکثر 100 کاراکتر می‌تواند باشد")]
        public string? CategoryName { get; set; }
            
        public string? Description { get; set; }
        public string? AssetId { get; set; }
    }
}
