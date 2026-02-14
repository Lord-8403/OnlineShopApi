namespace OnlineShopApi.Application.Services.CartServices.Commands.AddToCart
{
    public class AddToCartInputDto
    {
        public string? ProductId { get; set; }
        public string? UserId { get; set; }
        public int Quantity { get; set; }
    }
}
