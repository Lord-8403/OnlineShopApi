namespace OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission
{
    public class SetPermissionInputDto
    {
        public string? RoleId { get; set; }
        public List<string>? PermissionsId { get; set; }
    }
}
