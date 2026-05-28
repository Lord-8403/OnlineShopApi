using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineShopApi.Domain.Enums;
using OnlineShopApi.Application.Interfaces;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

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
        var rolePermissionCache = context.HttpContext.RequestServices.GetService<IRolePermissionCache>();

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

            var userId = principal.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == JwtRegisteredClaimNames.NameId ||
                c.Type.EndsWith("/nameidentifier"))?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new JsonResult("UserId not found in token") { StatusCode = 401 };
                return;
            }

            var roleId = principal.Claims.FirstOrDefault(c => c.Type == "RoleId")?.Value;

            context.HttpContext.Items["UserId"] = userId;
            context.HttpContext.Items["RoleId"] = roleId;

            if (!string.IsNullOrEmpty(_requiredPermissionName))
            {
                if (!Enum.TryParse(typeof(PermissionsEnum), _requiredPermissionName, out var permissionEnumObj))
                {
                    context.Result = new JsonResult($"Permission '{_requiredPermissionName}' not found") { StatusCode = 500 };
                    return;
                }
                var requiredPermissionId = ((int)(PermissionsEnum)permissionEnumObj).ToString();

                bool hasPermission = false;

                if (rolePermissionCache != null && !string.IsNullOrEmpty(roleId))
                {
                    hasPermission = rolePermissionCache.HasPermission(roleId, requiredPermissionId);
                }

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
            context.Result = new JsonResult("Invalid access token: " + ex.Message) { StatusCode = 401 };
        }
    }
}