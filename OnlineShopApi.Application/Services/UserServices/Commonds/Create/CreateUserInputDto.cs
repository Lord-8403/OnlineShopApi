using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.UserServices.Commands.Create
{
    public class CreateUserInputDto
    {
        [Required(ErrorMessage = "نام کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "نام کاربر نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MinLength(2, ErrorMessage = "نام کاربر باید حداقل 2 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "نام کاربر حداکثر 100 کاراکتر می‌تواند باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "رمز عبور حداکثر 100 کاراکتر می‌تواند باشد")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "رمز عبور باید حداقل شامل یک حرف کوچک، یک حرف بزرگ و یک عدد باشد")]
        public string Password { get; set; }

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

        [Required(ErrorMessage = "شناسه نقش الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه نقش نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه نقش حداکثر 50 کاراکتر می‌تواند باشد")]
        public string RoleId { get; set; }
    }
}