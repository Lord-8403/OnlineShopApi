using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Update
{
    public class IsPublishedUpdateProductInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه محصول نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string Id { get; set; }
        public bool IsPublished { get; set; }
    }
}
