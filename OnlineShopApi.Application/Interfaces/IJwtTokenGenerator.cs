using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        public string GenerateAccessToken(string userId, List<string> permissions);
        public string GenerateAccessToken(string userId, List<int> permissionIds);
        public string GenerateRefreshToken();
        public (bool IsExpired, string? UserId) IsAccessTokenExpired(string accessToken);
        public bool IsRefreshTokenExpired(string refreshToken);
    }
}
