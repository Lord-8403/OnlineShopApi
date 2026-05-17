using OnlineShopApi.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission
{
    public class SetPermissionInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string RoleId { get; set; }
        public List<int>? PermissionsId { get; set; }
    }
}
