using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CartServices.Commands.Pay
{
    public class PayInputDto
    {
        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }
    }
}
