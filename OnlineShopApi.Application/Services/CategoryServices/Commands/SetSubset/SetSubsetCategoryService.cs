using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.SetSubset
{
    public class SetSubsetCategoryService : ISetSubsetCategoryService
    {
        private readonly IMainContext _mainContext;
        public SetSubsetCategoryService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto SetSub(SetSubsetCategoryInputDto model)
        {
            var result = new GenericResultDto();

            var currentUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId &&
            u.IsActive &&
            !u.IsDeleted);

            if (currentUser is null)
            {
                return result.OperationFailed("کاربری با این شناسه پیدا نشد");
            }

            var userRole = _mainContext.UserInRoles.First(r => r.UserId == currentUser.Id);

            var role = _mainContext.Roles.SingleOrDefault(s => s.Id == userRole.RoleId);

            if (role is null)
            {
                return result.OperationFailed("چنین نقشی وجود ندارد");
            }

            if (!role.IsAdmin)
            {
                return result.OperationFailed("فقط ادمین میتواند دسته بندی ها را تغییر دهد");
            }

            var currentCategory = _mainContext.Categories.SingleOrDefault(c => c.Id == model.CategoryId);

            if (currentCategory is null)
            {
                return result.OperationFailed("دسته بندی با این شناسه پیدا نشد");
            }

            foreach (var item in model.SubsetId)
            {
                var sub = _mainContext.Categories.SingleOrDefault(s => s.Id == item);

                var isCircular = IsCircularDependency(currentCategory.Id, sub.Id);

                if (isCircular)
                {
                    return result.OperationFailed("نمیتوان یک دسته بندی را زیر مجموعه خودش قرار داد");
                }

                sub.ParentId = currentCategory.Id;
                _mainContext.Categories.Update(sub);
            }

            _mainContext.SaveChanges();

            return result.OperationSuccessful("لیست دسته بندی ها آپدیت شد");
        }

        private bool IsCircularDependency(string parentId, string childId)
        {
            var currentId = childId;
            var visited = new HashSet<string>();

            while (!string.IsNullOrEmpty(currentId))
            {
                if (currentId == parentId)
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
    }

    public class SetSubsetCategoryInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        public string CategoryId { get; set; }
        public List<string> SubsetId { get; set; }
    }
}
