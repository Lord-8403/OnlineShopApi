//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.IdentityModel.Tokens;
//using OnlineShopApi.Application.Interfaces;
//using System;
//using System.IdentityModel.Tokens.Jwt;
//using System.Linq;
//using System.Security.Claims;
//using System.Text;
//using System.Text.Json;

//[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
//public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
//{
//    private readonly string _permission;

//    public JwtAuthorizeAttribute(string permission)
//    {
//        _permission = permission;
//    }

//    public void OnAuthorization(AuthorizationFilterContext context)
//    {
//        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
//        var policyCache = context.HttpContext.RequestServices.GetRequiredService<IPolicyCache>();

//        var jwtSettings = configuration.GetSection("Jwt");
//        var key = jwtSettings["Key"];
//        var issuer = jwtSettings["Issuer"];
//        var audience = jwtSettings["Audience"];

//        var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
//        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
//        {
//            context.Result = new JsonResult("Access token not found");
//            return;
//        }

//        var accessToken = authHeader.Replace("Bearer ", "");
//        var tokenHandler = new JwtSecurityTokenHandler();
//        var tokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
//            ValidateIssuer = true,
//            ValidIssuer = issuer,
//            ValidateAudience = true,
//            ValidAudience = audience,
//            ValidateLifetime = true,
//            ClockSkew = TimeSpan.Zero
//        };

//        try
//        {
//            var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out var validatedToken);

//            var userId = principal.Claims.FirstOrDefault(c =>
//                c.Type == ClaimTypes.NameIdentifier ||
//                c.Type == JwtRegisteredClaimNames.NameId ||
//                c.Type.EndsWith("/nameidentifier"))?.Value;

//            if (string.IsNullOrEmpty(userId))
//            {
//                context.Result = new JsonResult("UserId not found in token");
//                return;
//            }

//            context.HttpContext.Items["UserId"] = userId;

//            if (!string.IsNullOrEmpty(_permission))
//            {
//                var permissionClaims = principal.Claims
//                    .Where(c => c.Type == "Permission")
//                    .Select(c => c.Value)
//                    .SelectMany(v =>
//                    {
//                        if (v.StartsWith("[") && v.EndsWith("]"))
//                        {
//                            try
//                            {
//                                return JsonSerializer.Deserialize<string[]>(v) ?? new string[0];
//                            }
//                            catch
//                            {
//                                return new string[0];
//                            }
//                        }
//                        return new string[] { v };
//                    }).Select(p => p.Trim()).ToList();

//                var hasPermission = permissionClaims.Any(p => string.Equals(p, _permission, StringComparison.OrdinalIgnoreCase));

//                if (!hasPermission)
//                {
//                    context.Result = new JsonResult("شما مجوز این عملیات را ندارید"); 
//                    return;
//                }

//            }
//        }
//        catch (SecurityTokenExpiredException)
//        {
//            context.Result = new JsonResult("Access token expired");
//        }
//        catch (SecurityTokenInvalidSignatureException)
//        {
//            context.Result = new JsonResult("Invalid token signature");
//        }
//        catch (Exception ex)
//        {
//            context.Result = new JsonResult("Invalid access token: " + ex.Message);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineShopApi.Domain.Enums; // Namespace Enum شما
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _requiredPermissionName;
    public JwtAuthorizeAttribute(string requiredPermissionName = null)
    {
        _requiredPermissionName = requiredPermissionName;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var jwtSettings = configuration.GetSection("Jwt");

        string key = jwtSettings["Key"];
        string issuer = jwtSettings["Issuer"];
        string audience = jwtSettings["Audience"];

        var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            context.Result = new JsonResult("Access token not found") { StatusCode = 401 };
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParams = new TokenValidationParameters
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
            var principal = tokenHandler.ValidateToken(token, validationParams, out var validatedToken);

            // گرفتن UserId
            var userId = principal.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == JwtRegisteredClaimNames.NameId ||
                c.Type.EndsWith("/nameidentifier"))?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new JsonResult("UserId not found in token") { StatusCode = 401 };
                return;
            }

            context.HttpContext.Items["UserId"] = userId;

            // بررسی پرمیشن‌ها
            if (!string.IsNullOrEmpty(_requiredPermissionName))
            {
                // گرفتن مقدار عددی Enum از نام
                if (!Enum.TryParse(typeof(PermissionsEnum), _requiredPermissionName, out var permissionEnumObj))
                {
                    context.Result = new JsonResult($"Permission '{_requiredPermissionName}' not found") { StatusCode = 500 };
                    return;
                }
                var requiredPermissionId = ((PermissionsEnum)permissionEnumObj).GetHashCode().ToString();

                // گرفتن لیست پرمیشن‌ها از توکن
                var permissionClaims = principal.Claims
                    .Where(c => c.Type == "Permission")
                    .SelectMany(c =>
                    {
                        try
                        {
                            if (c.Value.StartsWith("[") && c.Value.EndsWith("]"))
                                return JsonSerializer.Deserialize<string[]>(c.Value) ?? Array.Empty<string>();
                            return new string[] { c.Value };
                        }
                        catch
                        {
                            return Array.Empty<string>();
                        }
                    })
                    .Select(p => p.Trim())
                    .ToList();

                bool hasPermission = permissionClaims.Any(p =>
                    string.Equals(p, requiredPermissionId, StringComparison.OrdinalIgnoreCase));

                if (!hasPermission)
                {
                    context.Result = new JsonResult("شما مجوز این عملیات را ندارید") { StatusCode = 403 };
                    return;
                }
            }
        }
        catch (SecurityTokenExpiredException)
        {
            context.Result = new JsonResult("Access token expired") { StatusCode = 401 };
        }
        catch (SecurityTokenInvalidSignatureException)
        {
            context.Result = new JsonResult("Invalid token signature") { StatusCode = 401 };
        }
        catch (Exception ex)
        {
            context.Result = new JsonResult("Invalid access token" + ex.Message) { StatusCode = 401 };
        }
    }
}