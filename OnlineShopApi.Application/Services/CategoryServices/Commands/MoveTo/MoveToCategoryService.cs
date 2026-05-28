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
    public class MoveToCategoryService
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
                return result.OperationFailed();
            }

            var parentCategory = _mainContext.Categories.SingleOrDefault(p => p.Id == model.NewParentId);



            currentCategory.ParentId = model.NewParentId;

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
