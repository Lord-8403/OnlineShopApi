using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Security;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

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

        public LoginOutputDto Login(LoginInputDto model)
        {
            var operationResult = new LoginOutputDto();

            var user = _mainContext.Users.SingleOrDefault(p => p.Email == model.Email && !p.IsDeleted);

            if (user == null)
            {
                //return operationResult.OperationFailed("نام کاربری پیدا نشد");

                return new LoginOutputDto
                {
                    IsSuccess = false,
                    Message = "نام کاربری پیدا نشد",
                    AccessToken = null,
                    UserId = null
                };
            }

            var IsPasswordValid = _passwordHasher.VerifyPassword(model.Password, user.Password);

            if (!IsPasswordValid)
            {
                //return operationResult.OperationFailed("رمز عبور اشتباه");

                return new LoginOutputDto
                {
                    IsSuccess = false,
                    Message = "رمز عبور اشتباه",
                    AccessToken = null,
                    UserId = null
                };
            }

            var roleId = _mainContext.UserInRoles.Where(x => x.UserId == user.Id).Select(x => x.RoleId).Single();

            var permissionIds = _mainContext.RoleInPermissions.Where(x => x.RoleId == roleId).Select(x => x.PermissionId).ToList();

            //var permissions = _mainContext.Permissions.Where(p => permissionIds.Contains(p.Id)).Select(p => p.Id).ToList();

            var permissions = permissionIds.Where(p => Enum.IsDefined(typeof(PermissionsEnum), p)).AsQueryable().ToList();

            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user.Id.ToString(), permissions);
            
            user.RefreshToken = refreshToken;
            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            //return operationResult.OperationSuccessful(accessToken, $"Welcome {user.Name}");

            return new LoginOutputDto
            {
                IsSuccess = true,
                Message = $"Welcome {user.Name}",
                AccessToken = accessToken,
                UserId = user.Id
            };
        }
    }
}

public class LoginOutputDto
{
    public string? AccessToken { get; set; }
    public string? Message { get; set; }
    public bool IsSuccess { get; set; }
    public string? UserId { get; set; }
}

