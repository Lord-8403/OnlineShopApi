using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.RoleServices.Commonds.Create
{
    public class CreateRoleInputDto
    {
        [Required(ErrorMessage = "نام الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نام نمی‌تواند خالی یا فقط فاصله باشد")]
        [MinLength(2, ErrorMessage = "نام باید حداقل 2 کاراکتر باشد")]
        [MaxLength(50, ErrorMessage = "نام حداکثر 50 کاراکتر می‌تواند باشد")]
        public string RoleName { get; set; }
    }
}
