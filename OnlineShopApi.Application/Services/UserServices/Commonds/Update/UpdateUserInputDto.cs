using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.UserServices.Commands.Update
{
    public class UpdateUserInputDto
    {
        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه کاربر نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "نام کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نام کاربر نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MinLength(2, ErrorMessage = "نام کاربر باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام کاربر حداکثر 100 کاراکتر می‌تواند باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست")]
        [MaxLength(200, ErrorMessage = "ایمیل حداکثر 200 کاراکتر می‌تواند باشد")]
        public string Email { get; set; }

        [Required(ErrorMessage = "شماره تلفن الزامی است")]
        [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره تلفن باید 11 رقم و با 09 شروع شود")]
        public string Phone { get; set; }

        //[RegularExpression(@"\S+", ErrorMessage = "شناسه فایل نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        //[MaxLength(50, ErrorMessage = "شناسه فایل حداکثر 50 کاراکتر می‌تواند باشد")]
        //public string? AssetId { get; set; }

        [Required(ErrorMessage = "نقش کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نقش کاربر نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "نقش کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string RoleId { get; set; }
    }
}