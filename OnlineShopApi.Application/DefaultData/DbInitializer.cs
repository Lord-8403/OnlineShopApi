using Microsoft.Extensions.DependencyInjection;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;

public static class DbInitializer
{
    public static void Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IMainContext>();
        var hash = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        if (context.Users.Any(u => u.Email == "arsam"))
            return;

        var role = new Role
        {
            RoleName = "Admin"
        };

        context.Roles.Add(role);
        context.SaveChanges();

        var permissions = Enum
            .GetValues(typeof(PermissionsEnum))
            .Cast<PermissionsEnum>()
            .Select(p => (int)p)
            .ToList();

        //var allPermissions = context.Permissions
        //    .Select(p => p.Id)
        //    .ToList();

        var rolePermissions = permissions
            .Select(p => new RoleInPermission
            {
                RoleId = role.Id,
                PermissionId = p
            })
            .ToList();

        context.RoleInPermissions.AddRange(rolePermissions);

        var user = new User
        {
            Name = "arsam",
            Email = "arsam",
            Phone = "0917",
            Password = hash.HashPassword("asd"),
            Role = role.RoleName
        };

        var newUserInRole = new UserInRole
        {
            UserId = user.Id,
            RoleId = role.Id,
        };

        context.UserInRoles.Add(newUserInRole);
        context.Users.Add(user);
        context.SaveChanges();
    }
}