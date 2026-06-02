using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRolePermissionRepository
    {
        HashSet<string> GetPermissionsByRoleId(string roleId);
        Task<HashSet<string>> GetPermissionsByRoleIdAsync(string roleId);
        Dictionary<string, HashSet<string>> GetAllRolePermissions();
    }
}