using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Security;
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

        public LoginService(IMainContext mainContext, IJwtTokenGenerator jwtTokenGenerator, IPasswordHasher passwordHasher)
        {
            _mainContext = mainContext;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHasher = passwordHasher;
        }

        public AuthenticationResultDto Login(LoginInputDto model)
        {
            var operationResult = new AuthenticationResultDto();
            var user = _mainContext.Users.SingleOrDefault(p => p.Email == model.Email && !p.IsDeleted);

            if (user == null)
            {
                return operationResult.OperationFailed("erfan", "User not found");
            }

            var IsPasswordValid = _passwordHasher.VerifyPassword(model.Password, user.Password);

            if (!IsPasswordValid)
            {
                return operationResult.OperationFailed("erfan", "Wrong password");
            }

            var roleId = _mainContext.UserInRoles.Where(x => x.UserId == user.Id).Select(x => x.RoleId).Single();

            var permissionIds = _mainContext.RoleInPermissions.Where(x => x.RoleId == roleId).Select(x => x.PermissionId).ToList();

            var permissions = _mainContext.Permissions.Where(p => permissionIds.Contains(p.Id)).Select(p => p.Name).ToList();

            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user.Id.ToString(), permissions);
            
            user.RefreshToken = refreshToken;
            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful(accessToken, $"Welcome {user.Name}");
        }
    }
}

