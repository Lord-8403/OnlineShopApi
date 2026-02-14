namespace OnlineShopApi.Application.Services.UserServices.Commonds.Update
{
    public class UpdateUserInputDto
    {
        public string? UserId { get; set; }
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
    }
}
