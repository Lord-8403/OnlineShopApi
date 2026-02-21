using OnlineShopApi.Domain.Enums;

namespace OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission
{
    public class SetPermissionInputDto
    {
        public string? RoleId { get; set; }
        public List<int>? PermissionsId { get; set; }
    }
}
