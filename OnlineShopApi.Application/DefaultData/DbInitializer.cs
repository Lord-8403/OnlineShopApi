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

        if (context.Users.Any(u => u.Name == "arsam") || context.Users.Any(u => u.Name == "erfan"))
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

        var permissions = Enum
            .GetValues(typeof(PermissionsEnum))
            .Cast<PermissionsEnum>()
            .Select(p => (int)p)
            .ToList();

        var adminPermissions = permissions
            .Select(p => new RoleInPermission
            {
                RoleId = adminRole.Id,
                PermissionId = p
            })
            .ToList();

        var filter = new List<int> { 2, 8, 16, 19, 20, 21, 22, 23, 24, 25, 29, 30, 31, 32, 34, 48 };

        var userPermissions = filter
            .Select(p => new RoleInPermission
            {
                RoleId = userRole.Id,
                PermissionId = p
            })
            .ToList();

        context.RoleInPermissions.AddRange(adminPermissions);
        context.RoleInPermissions.AddRange(userPermissions);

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
        context.Users.Add(erfan);
        context.Users.Add(arsam);

        var newCate = new Category
        {
            ParentId = "",
            Name = "Cate1",
            Description = "description"
        };

        context.Categories.Add(newCate);

        for (int i = 0; i < 50; i++)
        {
            var newProduct = new Product
            {
                Name = $"Product{i}",
                IsPublished = true,
                Price = 10000,
                Description = $"Description {i}",
                Entity = i,
                CategoryId = newCate.Id,
                CategoryName = newCate.Name
            };

            context.Products.Add(newProduct);
        }

        context.SaveChanges();
    }
}