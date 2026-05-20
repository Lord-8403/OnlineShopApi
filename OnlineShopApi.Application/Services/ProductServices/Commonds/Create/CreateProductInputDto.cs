using Microsoft.AspNetCore.Http;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.ProductServices.Commands.Create
{
    public class CreateProductInputDto
    {
        [Required(ErrorMessage = "نام محصول الزامی است")]
        [MinLength(2, ErrorMessage = "نام محصول باید حداقل 2 کاراکتر باشد")]
        [MaxLength(1000, ErrorMessage = "نام محصول حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string Name { get; set; }

        [MaxLength(3000, ErrorMessage = "توضیحات محصول حداکثر 3000 کاراکتر می‌تواند باشد")]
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
        [MaxLength(50, ErrorMessage = "شناسه دسته‌بندی حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? CategoryId { get; set; }
    }
}