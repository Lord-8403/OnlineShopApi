using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Auth.SignUp
{
    public class SignUpService : ISignUpService
    {
        private readonly IMainContext _mainContext;
        private readonly IPasswordHasher _passwordHasher;
        public SignUpService(IMainContext mainContext,
            IPasswordHasher passwordHasher)
        {
            _mainContext = mainContext;
            _passwordHasher = passwordHasher;
        }

        public GenericResultDto SignUp(SignUpInputDto input)
        {
            var result = new GenericResultDto();


            var userEmailExist = _mainContext.Users.SingleOrDefault(s => s.Email == input.Email && !s.IsDeleted);
            var userNameExist = _mainContext.Users.SingleOrDefault(s => s.Name == input.Name && !s.IsDeleted);
            var userPhoneExist = _mainContext.Users.SingleOrDefault(s => s.Phone == input.Phone && !s.IsDeleted);

            var roleExist = _mainContext.Roles.SingleOrDefault(r => r.RoleName == "User");

            if (userEmailExist is not null)
            {
                return result.OperationFailed("Email already is exist!!");
            }

            if (userNameExist is not null)
            {
                return result.OperationFailed("UserName is already exist!!");
            }

            if (userPhoneExist is not null)
            {
                return result.OperationFailed("Phone is already exist!!");
            }

            if (roleExist is null)
            {
                return result.OperationFailed("خطا در پیدا کردن نقش کاربر");
            }

            var hash = _passwordHasher.HashPassword(input.Password);

            var newUser = new User
            {
                Name = input.Name,
                Password = hash,
                Email = input.Email,
                Phone = input.Phone,
                Role = roleExist.RoleName,
            };

            var newUserInRole = new UserInRole
            {
                UserId = newUser.Id,
                RoleId = roleExist.Id
            };

            _mainContext.UserInRoles.Add(newUserInRole);
            _mainContext.Users.Add(newUser);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("کاربر اضافه شد");
        }
    }

    public class SignUpInputDto
    {
        [Required(ErrorMessage = "نام کاربر الزامی است")]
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
    }
}
