using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Persistence.Contexts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineShopApi.Persistence.Repositories
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RolePermissionRepository(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public HashSet<string> GetPermissionsByRoleId(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
                return new HashSet<string>();

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IMainContext>();

            return context.RoleInPermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId.ToString())
                .ToHashSet();
        }

        public async Task<HashSet<string>> GetPermissionsByRoleIdAsync(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
                return new HashSet<string>();

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IMainContext>();

            var permissions = await context.RoleInPermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId.ToString())
                .ToListAsync();

            return permissions.ToHashSet();
        }

        public Dictionary<string, HashSet<string>> GetAllRolePermissions()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IMainContext>();

            return context.RoleInPermissions
                .GroupBy(rp => rp.RoleId)
                .ToDictionary(
                    g => g.Key.ToString(),
                    g => g.Select(rp => rp.PermissionId.ToString()).ToHashSet()
                );
        }
    }
}