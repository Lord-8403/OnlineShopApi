using System.Collections.Generic;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRolePermissionCache
    {
        bool HasPermission(string roleId, string permissionId);
        void InvalidateRole(string roleId);
        void RefreshRole(string roleId, HashSet<string> newPermissions);
        void RefreshCache(Dictionary<string, HashSet<string>> newRolePermissions);
        void Load(Dictionary<string, HashSet<string>> rolePermissions);
    }
}