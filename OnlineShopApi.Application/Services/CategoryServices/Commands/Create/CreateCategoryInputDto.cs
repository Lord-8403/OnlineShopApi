using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CategoryServices.Commands.Create
{
    public class CreateCategoryInputDto
    {
        [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
        [MinLength(2, ErrorMessage = "نام دسته‌بندی باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام دسته‌بندی حداکثر 100 کاراکتر می‌تواند باشد")]
        public string? Name { get; set; }

        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? ParentId { get; set; }

        public string? AssetId { get; set; }
        public string? Description { get; set; }
    }
}