using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineShopApi.Application.Interfaces;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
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
            var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();

            var jwtSettings = configuration.GetSection("Jwt");
            var key = jwtSettings["Key"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                context.Result = new JsonResult("Access token not found");
                return;
            }

            var accessToken = authHeader.Replace("Bearer ", "");

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero 
            };

            try
            {
                var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out var validatedToken);

                // ذخیره UserId
                var userId = principal.Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.NameIdentifier ||
                    c.Type == JwtRegisteredClaimNames.NameId ||
                    c.Type.EndsWith("/nameidentifier"))?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    context.Result = new JsonResult("UserId not found in token");
                    return;
                }

                context.HttpContext.Items["UserId"] = userId;

                // چک permission
                if (!string.IsNullOrEmpty(_permission))
                {
                    var permissionClaims = principal.Claims
                        .Where(c => c.Type == "Permission")
                        .Select(c => c.Value)
                        .SelectMany(v =>
                        {
                            if (v.StartsWith("[") && v.EndsWith("]"))
                            {
                                try
                                {
                                    return JsonSerializer.Deserialize<string[]>(v) ?? new string[0];
                                }
                                catch
                                {
                                    return new string[0];
                                }
                            }

                            return new string[] { v };
                        })
                        .Select(p => p.Trim())
                        .ToList();

                    var hasPermission = permissionClaims
                        .Any(p => string.Equals(p, _permission, StringComparison.OrdinalIgnoreCase));

                    if (!hasPermission)
                    {
                        context.Result = new JsonResult("شما مجوز این عملیات را ندارید");
                        return;
                    }
                }
            }
            catch (SecurityTokenExpiredException)
            {
                context.Result = new JsonResult("Access token expired");
            }
            catch (SecurityTokenInvalidIssuerException)
            {
                context.Result = new JsonResult("Invalid issuer");
            }
            catch (SecurityTokenInvalidAudienceException)
            {
                context.Result = new JsonResult("Invalid audience");
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                context.Result = new JsonResult("Invalid token signature");
            }
            catch (Exception ex)
            {
                context.Result = new JsonResult("Invalid access token" + ex.Message);
            }
        }
    }
}
