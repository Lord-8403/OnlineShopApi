namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductDto
    {
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public bool IsPublished { get; set; }
        public decimal ProductPrice { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public decimal Discount { get; set; }
        public Uri? Path { get; set; }
        public string? CreationTime { get; set; }
        public string? CategoryName { get; set; }
    }
}
