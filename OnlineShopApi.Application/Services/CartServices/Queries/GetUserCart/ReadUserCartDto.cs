namespace OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart
{
    public class ReadUserCartDto
    {
        public string? CartItemId { get; set; }
        public string? productId { get; set; }
        public string? ProductName { get; set; }
        public int ProductPrice { get; set; }
        public int Quantity { get; set; }
    }
}
