using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.Delete
{
    public class DeleteCategoryService : IDeleteCategoryService
    {
        private readonly IMainContext _mainContext;
        public DeleteCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Delete(DeleteCategoryInputDto model)
        {
            var result = new GenericResultDto();

            var category = _mainContext.Categories.SingleOrDefault(c => c.Id == model.CategoryId && !c.IsDeleted);

            if (category is null)
            {
                return result.OperationFailed("دسته بندیی با این شناسه یافت نشد");
            }

            category.IsDeleted = true;
            category.IsActive = false;
            category.DeletionTime = DateTime.Now;

            _mainContext.Categories.Update(category);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("دسته بندی حذف شد"); ;
        }
    }

    public class DeleteCategoryInputDto
    {
        [Required(ErrorMessage = "شناسه دسته‌بندی الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string CategoryId { get; set; }
    }
}