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

            var currentCategory = _mainContext.Categories
                .SingleOrDefault(c => c.Id == model.CategoryId && !c.IsDeleted);

            if (currentCategory is null)
            {
                return result.OperationFailed("دسته‌بندی مورد نظر یافت نشد");
            }

            if (string.IsNullOrWhiteSpace(model.NewParentId))
            {
                currentCategory.ParentId = null;

                _mainContext.Categories.Update(currentCategory);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("دسته‌بندی به ریشه منتقل شد");
            }

            var newParent = _mainContext.Categories
                .SingleOrDefault(c => c.Id == model.NewParentId && !c.IsDeleted);

            if (newParent is null)
            {
                return result.OperationFailed("والد جدید یافت نشد");
            }

            if (currentCategory.Id == model.NewParentId)
            {
                return result.OperationFailed("یک دسته‌بندی نمی‌تواند والد خودش باشد");
            }

            if (IsCircularDependency(currentCategory.Id, model.NewParentId))
            {
                return result.OperationFailed("این انتقال باعث ایجاد حلقه در ساختار درخت می‌شود");
            }

            if (IsChildOf(currentCategory.Id, model.NewParentId))
            {
                return result.OperationFailed("نمی‌توان یک دسته‌بندی را به زیرمجموعه خودش منتقل کرد");
            }

            currentCategory.ParentId = model.NewParentId;

            _mainContext.Categories.Update(currentCategory);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("دسته‌بندی با موفقیت منتقل شد");
        }

        private bool IsCircularDependency(string categoryId, string newParentId)
        {
            var currentId = newParentId;
            var visited = new HashSet<string>();

            while (!string.IsNullOrEmpty(currentId))
            {
                if (currentId == categoryId)
                    return true;

                if (visited.Contains(currentId))
                    return false;

                visited.Add(currentId);

                var category = _mainContext.Categories
                    .FirstOrDefault(c => c.Id == currentId && !c.IsDeleted);

                currentId = category?.ParentId;
            }

            return false;
        }

        private bool IsChildOf(string categoryId, string newParentId)
        {
            var currentId = newParentId;

            while (!string.IsNullOrEmpty(currentId))
            {
                var category = _mainContext.Categories
                    .FirstOrDefault(c => c.Id == currentId && !c.IsDeleted);

                if (category?.ParentId == categoryId)
                    return true;

                currentId = category?.ParentId;
            }

            return false;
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
