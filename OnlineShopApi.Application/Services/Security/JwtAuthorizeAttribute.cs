using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineShopApi.Domain.Enums; 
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

            if (!string.IsNullOrEmpty(_requiredPermissionName))
            {
                if (!Enum.TryParse(typeof(PermissionsEnum), _requiredPermissionName, out var permissionEnumObj))
                {
                    context.Result = new JsonResult($"Permission '{_requiredPermissionName}' not found") { StatusCode = 500 };
                    return;
                }
                var requiredPermissionId = ((PermissionsEnum)permissionEnumObj).GetHashCode().ToString();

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