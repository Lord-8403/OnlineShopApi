using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.Create
{
    public class CreateCategoryInputDto
    {
        [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نام دسته‌بندی نمی‌تواند فقط شامل فاصله یا خالی باشد")]
        [MinLength(2, ErrorMessage = "نام دسته‌بندی باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام دسته‌بندی حداکثر 100 کاراکتر می‌تواند باشد")]
        public string? Name { get; set; }
    }
}