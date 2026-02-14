namespace OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart
{
    public class ReadUserCartOutputDto
    {
        public List<ReadUserCartDto>? Carts { get; set; }
        public bool? IsExist { get; set; }
        public string? Message { get; set; }
        public string? CartId { get; set; }
    }
}
