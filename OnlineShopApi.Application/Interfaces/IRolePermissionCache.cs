using System.Collections.Generic;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRolePermissionCache
    {
        void Load(Dictionary<string, HashSet<string>> rolePermissions);
        bool HasPermission(string roleId, string permissionId);
        Dictionary<string, HashSet<string>> GetAll();
        void ClearCache();
        void RefreshCache(Dictionary<string, HashSet<string>> newRolePermissions);
    }
}