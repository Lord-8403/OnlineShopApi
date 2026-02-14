namespace OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart
{
    public class RemoveFromCartInputDto
    {
        public string? UserId { get; set; }
        public string? ProductId { get; set; }
    }
}
