namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductInputDto
    {
        public string? SearchText { get; set; }
        public int? FromPrice { get; set; }
        public int? ToPrice { get; set; }
        public string? Category { get; set; }
        public bool IsPublished { get; set; }
        public bool IsDeleted { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
