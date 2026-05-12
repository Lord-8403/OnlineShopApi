using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart
{
    public class ReadUserCartInputDto
    {
        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه کاربر نمی‌تواند فقط شامل فاصله یا خالی باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }
    }
}
