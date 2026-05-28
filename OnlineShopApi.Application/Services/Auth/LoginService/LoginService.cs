using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Security;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShopApi.Application.Services.Auth.Login
{
    public class LoginService : ILoginService
    {
        private readonly IMainContext _mainContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IPasswordHasher _passwordHasher;

        public LoginService(IMainContext mainContext,
            IJwtTokenGenerator jwtTokenGenerator,
            IPasswordHasher passwordHasher)
        {
            _mainContext = mainContext;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHasher = passwordHasher;
        }

        public AuthenticationResultDto Login(LoginInputDto model)
        {
            var result = new AuthenticationResultDto();

            var user = _mainContext.Users
                .SingleOrDefault(p => (p.Name == model.UserNameOrEmail || p.Email == model.UserNameOrEmail) && !p.IsDeleted);

            if (user is null)
            {
                return result.OperationFailed("نام کاربری یا رمز عبور اشتباه است");
                //return new LoginOutputDto
                //{
                //    IsSuccess = false,
                //    Message = "نام کاربری یا رمز عبور اشتباه است",
                //    AccessToken = null,
                //    UserId = null
                //};
            }

            // 2️⃣ بررسی رمز عبور
            var isPasswordValid = _passwordHasher.VerifyPassword(model.Password, user.Password);

            if (!isPasswordValid)
            {
                return result.OperationFailed("نام کاربری یا رمز عبور اشتباه است");
                //return new LoginOutputDto
                //{
                //    IsSuccess = false,
                //    Message = "نام کاربری یا رمز عبور اشتباه است",
                //    AccessToken = null,
                //    UserId = null
                //};
            }

            var roleId = _mainContext.UserInRoles
                .Where(x => x.UserId == user.Id)
                .Select(x => x.RoleId)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(roleId))
            {
                return result.OperationFailed("نقشی برای کاربر تعریف نشده است");
                //return new LoginOutputDto
                //{
                //    IsSuccess = false,
                //    Message = "نقشی برای کاربر تعریف نشده است",
                //    AccessToken = null,
                //    UserId = null
                //};
            }

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user.Id, roleId);

            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken(user.Id);

            user.RefreshToken = refreshToken;
            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return result.OperationSuccessful(accessToken, user.Id, $"خوش آمدید {user.Name}");
            //return new LoginOutputDto
            //{
            //    IsSuccess = true,
            //    Message = $"خوش آمدید {user.Name}",
            //    AccessToken = accessToken,
            //    UserId = user.Id
            //};
        }
    }

    public class LoginOutputDto
    {
        public string? AccessToken { get; set; }
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
        public string? UserId { get; set; }
    }
}