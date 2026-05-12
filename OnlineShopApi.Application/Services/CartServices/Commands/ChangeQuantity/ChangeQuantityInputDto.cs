using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity
{
    public class ChangeQuantityInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه محصول نمی‌تواند فقط شامل فاصله یا خالی باشد")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه کاربر نمی‌تواند فقط شامل فاصله یا خالی باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "تعداد محصول الزامی است")]
        [Range(1, 100, ErrorMessage = "تعداد محصول باید بین 1 تا 100 باشد")]
        public int Quantity { get; set; }
    }
}
