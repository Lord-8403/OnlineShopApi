namespace OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity
{
    public class ChangeQuantityInputDto
    {
        public string? ProductId { get; set; }
        public string? UserId { get; set; }
        public int Quantity { get; set; }
    }
}
