using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart
{
    public class RemoveFromCartInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }
    }
}
