namespace OnlineShopApi.Application.Services.UserServices.Commonds.Create
{
    public class CreateUserInputDto
    {
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? AssetId { get; set; }
        public string? RoleId { get; set; }
    }
}
