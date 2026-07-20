namespace OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart
{
    public class ReadUserCartDto
    {
        public string? CartItemId { get; set; }
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public Uri Path { get; set; }
        public int Quantity { get; set; }
    }
}
