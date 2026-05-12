using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.ProductServices.Commands.Update
{
    public class UpdateProductInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه محصول نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "نام محصول الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نام محصول نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MinLength(2, ErrorMessage = "نام محصول باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام محصول حداکثر 100 کاراکتر می‌تواند باشد")]
        public string ProductName { get; set; }

        [MaxLength(1000, ErrorMessage = "توضیحات محصول حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "قیمت محصول الزامی است")]
        [Range(0, 1000000000, ErrorMessage = "قیمت محصول باید بین 0 تا 1,000,000,000 باشد")]
        public decimal Price { get; set; }

        public bool IsPublished { get; set; }

        [Required(ErrorMessage = "تعداد موجودی الزامی است")]
        [Range(0, 100000, ErrorMessage = "تعداد موجودی باید بین 0 تا 100,000 باشد")]
        public int Entity { get; set; }

        [MaxLength(50, ErrorMessage = "شناسه فایل حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? AssetId { get; set; }

        [Required(ErrorMessage = "شناسه دسته‌بندی الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه دسته‌بندی نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه دسته‌بندی حداکثر 50 کاراکتر می‌تواند باشد")]
        public string CategoryId { get; set; }

        [Range(0, 100, ErrorMessage = "تعداد موجودی باید بین 0 تا 100 باشد")]
        public decimal Discount { get; set; }
    }
}