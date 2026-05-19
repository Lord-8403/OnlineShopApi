namespace OnlineShopApi.Application.Services.UserServices.Queries.Read
{
    public class ReadUserInputDto
    {
        public string? SearchName { get; set; }
        public string? SearchRole { get; set; }
        public bool IsDeleted { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
