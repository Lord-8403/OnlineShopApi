namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public bool IsPublished { get; set; }
        public int Price { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public string? CreationTime { get; set; }
        public string? CategoryName { get; set; }
    }
}
