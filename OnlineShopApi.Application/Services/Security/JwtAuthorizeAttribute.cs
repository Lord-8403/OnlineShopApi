using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using OnlineShopApi.Application.Interfaces;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;

namespace OnlineShopApi.Common.Security
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string? _permission;

        public JwtAuthorizeAttribute(string permission)
        {
            _permission = permission;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                context.Result = new JsonResult("Access token not found");
                return;
            }

            var accessToken = authHeader.Replace("Bearer ", "");
            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);

            // 1. چک Expiration
            if (jwtToken.ValidTo < DateTime.UtcNow)
            {
                context.Result = new JsonResult("Access token expired");
                return;
            }

            // 2. ذخیره UserId
            var userId = jwtToken.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.NameIdentifier ||
            c.Type == JwtRegisteredClaimNames.NameId ||
            c.Type.EndsWith("/nameidentifier"))?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new JsonResult("UserId not found in token");
                return;
            }

            context.HttpContext.Items["UserId"] = userId;

            // 3. چک permission اگر تعریف شده
            if (!string.IsNullOrEmpty(_permission))
            {
                var permissionClaims = jwtToken.Claims
                    .Where(c => c.Type == "Permission")
                    .Select(c => c.Value)
                    .SelectMany(v =>
                    {
                        if (v.StartsWith("[") && v.EndsWith("]")) // JSON array
                        {
                            try { return JsonSerializer.Deserialize<string[]>(v) ?? new string[0]; }
                            catch { return new string[0]; }
                        }
                        return new string[] { v };
                    })
                    .Select(p => p.Trim())
                    .ToList();

                var hasPermission = permissionClaims
                    .Any(p => string.Equals(p, _permission, StringComparison.OrdinalIgnoreCase));

                if (!hasPermission)
                {
                    //context.Result = new ForbidResult();
                    context.Result = new JsonResult("شما مجوز این عملیات را ندارید");
                    return;
                }
            }
        }
    }
}