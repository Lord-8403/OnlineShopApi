using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        public string GenerateAccessToken(string userId, string roleId);
        public string GenerateRefreshToken(string userId);
        public bool IsRefreshTokenExpired(string refreshToken);
        public (bool IsExpired, string? UserId) IsAccessTokenExpired(string accessToken);
    }
}
