namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductInputDto
    {
        public string? SearchText { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
