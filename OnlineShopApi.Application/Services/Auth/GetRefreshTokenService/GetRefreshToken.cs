using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Auth.GetRefreshTokenService
{
    public class GetRefreshToken : IGetRefreshToken
    {
        private readonly IMainContext _mainContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public GetRefreshToken(IMainContext mainContext, IJwtTokenGenerator jwtTokenGenerator)
        {
            _mainContext = mainContext;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public AuthenticationResultDto GetRefresh(string userId)
        {
            var operationResult = new AuthenticationResultDto();

            var user = _mainContext.Users.SingleOrDefault(s => s.Id == userId && !s.IsDeleted);

            if (user is null)
            {
                return operationResult.OperationFailed("User not found");
            }

            if (user.RefreshToken is null)
            {
                return operationResult.OperationFailed("Refresh token not found. Please login");
            }

            var isRefreshTokenExpired = _jwtTokenGenerator.IsRefreshTokenExpired(user.RefreshToken);

            if (isRefreshTokenExpired)
            {
                return operationResult.OperationFailed("Refresh token is expire please login");
            }

            var roleId = _mainContext.UserInRoles.Where(l => l.UserId == user.Id).Select(x => x.RoleId).ToList();
            
            if (!roleId.Any())
            {
                return operationResult.OperationFailed("User has no roles");
            }

            var permissionIds = _mainContext.RoleInPermissions.Where(x => roleId.Contains(x.RoleId)).Select(x => x.PermissionId).Distinct().ToList();

            if (!permissionIds.Any())
            {
                return operationResult.OperationFailed("No permission found");
            }

            //var per = _mainContext.Permissions.Where(z => permissionIds.Contains(z.Id)).Select(n => n.Id).ToList();

            var per = permissionIds.Where(p => Enum.IsDefined(typeof(PermissionsEnum), p)).ToList();

            if (!per.Any())
            {
                return operationResult.OperationFailed("No permission found");
            }

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user.Id, per);

            return operationResult.OperationSuccessful(accessToken);
        }
    }
}
