namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Update
{
    public class UpdateProductInputDto
    {
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }
        public int Entity { get; set; }
        public string? AssetId { get; set; }
        public string? CategoryId { get; set; }
    }
}
