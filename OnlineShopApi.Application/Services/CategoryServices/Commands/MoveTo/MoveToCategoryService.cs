using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.MoveTo
{
    public class MoveToCategoryService : IMoveToCategoryService
    {
        private readonly IMainContext _mainContext;
        public MoveToCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Move(MoveToCategoryInputDto model)
        {
            var result = new GenericResultDto();

            var currentCategory = _mainContext.Categories.SingleOrDefault(c => c.Id == model.CategoryId && !c.IsDeleted);

            if (currentCategory is null)
            {
                return result.OperationFailed("دسته بندی با این شناسه پیدا نشد");
            }

            currentCategory.ParentId = model.NewParentId;

            _mainContext.Categories.Update(currentCategory);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("تغییر انجام شد");
        }
    }

    public class MoveToCategoryInputDto
    {
        [Required(ErrorMessage = "شناسه دسته‌بندی الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? CategoryId { get; set; }

        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? NewParentId { get; set; }
    }
}
