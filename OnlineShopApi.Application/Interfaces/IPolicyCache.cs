using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IPolicyCache
    {
        void Load(Dictionary<string, HashSet<string>> policies);
        Task LoadAsync(Dictionary<string, HashSet<string>> policies);
        bool HasPermission(string userId, string permissionName);
        Dictionary<string, HashSet<string>> GetAll();
        void ClearCache();
        void RefreshCache(Dictionary<string, HashSet<string>> newPolicies);
    }
}