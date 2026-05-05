namespace OnlineShopApi.Application.Services.UserServices.Queries.Read
{
    public class ReadUserDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        //public string? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? CreationTime { get; set; }
    }
}
