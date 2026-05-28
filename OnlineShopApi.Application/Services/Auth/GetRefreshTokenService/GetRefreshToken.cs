using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System.Linq;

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

            // 1️⃣ بررسی وجود کاربر
            var user = _mainContext.Users.SingleOrDefault(s => s.Id == userId && !s.IsDeleted);

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر یافت نشد");
            }

            // 2️⃣ بررسی وجود Refresh Token
            if (string.IsNullOrEmpty(user.RefreshToken))
            {
                return operationResult.OperationFailed("Refresh token یافت نشد. لطفاً وارد شوید");
            }

            // 3️⃣ بررسی انقضای Refresh Token
            var isRefreshTokenExpired = _jwtTokenGenerator.IsRefreshTokenExpired(user.RefreshToken);

            if (isRefreshTokenExpired)
            {
                return operationResult.OperationFailed("Refresh token منقضی شده است. لطفاً وارد شوید");
            }

            // 4️⃣ گرفتن RoleId کاربر
            var roleId = _mainContext.UserInRoles
                .Where(l => l.UserId == user.Id)
                .Select(x => x.RoleId)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(roleId))
            {
                return operationResult.OperationFailed("نقشی برای کاربر تعریف نشده است");
            }

            // 5️⃣ ساخت Access Token جدید (فقط با RoleId)
            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user.Id, roleId);

            // 6️⃣ (اختیاری) ساخت Refresh Token جدید و ذخیره آن
            var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken(user.Id);
            user.RefreshToken = newRefreshToken;
            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful(accessToken, user.Id);
        }
    }
}