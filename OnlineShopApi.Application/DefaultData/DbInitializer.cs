using Microsoft.Extensions.DependencyInjection;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Linq;

public static class DbInitializer
{
    public static void Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IMainContext>();
        var hash = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var rolePermissionCache = scope.ServiceProvider.GetRequiredService<IRolePermissionCache>();

        if (context.Users.Any(u => u.Name == "arsam") && context.Users.Any(u => u.Name == "erfan"))
            return;

        var adminRole = new Role
        {
            RoleName = "Admin",
            IsAdmin = true
        };

        var userRole = new Role
        {
            RoleName = "User",
            IsAdmin = false
        };

        context.Roles.Add(adminRole);
        context.Roles.Add(userRole);
        context.SaveChanges();

        var allPermissions = Enum
            .GetValues(typeof(PermissionsEnum))
            .Cast<PermissionsEnum>()
            .Select(p => (int)p)
            .ToList();

        var adminPermissions = allPermissions
            .Select(p => new RoleInPermission
            {
                RoleId = adminRole.Id,
                PermissionId = p
            })
            .ToList();

        var userPermissionIds = new List<int> { 2, 8, 16, 19, 20, 21, 22, 23, 24, 25, 29, 30, 31, 32, 34 };

        var userPermissions = userPermissionIds
            .Select(p => new RoleInPermission
            {
                RoleId = userRole.Id,
                PermissionId = p
            })
            .ToList();

        context.RoleInPermissions.AddRange(adminPermissions);
        context.RoleInPermissions.AddRange(userPermissions);
        context.SaveChanges();

        var arsam = new User
        {
            Name = "arsam",
            Email = "arsam",
            Phone = "0917",
            Password = hash.HashPassword("asd"),
            Role = adminRole.RoleName
        };

        var erfan = new User
        {
            Name = "erfan",
            Email = "erfan",
            Phone = "0917",
            Password = hash.HashPassword("asd"),
            Role = adminRole.RoleName
        };

        context.Users.Add(erfan);
        context.Users.Add(arsam);
        context.SaveChanges();

        var erfanUserInRole = new UserInRole
        {
            UserId = erfan.Id,
            RoleId = adminRole.Id,
        };

        var arsamUserInRole = new UserInRole
        {
            UserId = arsam.Id,
            RoleId = adminRole.Id,
        };

        context.UserInRoles.Add(erfanUserInRole);
        context.UserInRoles.Add(arsamUserInRole);
        context.SaveChanges();

        LoadRolePermissionsToCache(context, rolePermissionCache);
    }

    private static void LoadRolePermissionsToCache(IMainContext context, IRolePermissionCache cache)
    {
        var rolePermissions = context.RoleInPermissions
            .GroupBy(rp => rp.RoleId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(rp => rp.PermissionId.ToString()).ToHashSet()
            );

        if (rolePermissions.Any())
        {
            cache.RefreshCache(rolePermissions);
            Console.WriteLine($"✅ Cache loaded with {rolePermissions.Count} roles");
        }
        else
        {
            Console.WriteLine("⚠️ No role permissions found in database!");
        }
    }
}