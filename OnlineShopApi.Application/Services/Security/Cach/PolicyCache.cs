using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Security.Cach
{
    public class PolicyCache : IPolicyCache
    {
        private Dictionary<string, HashSet<string>> _policies = new();

        public void Load(Dictionary<string, HashSet<string>> policies)
        {
            _policies = policies;
        }

        public bool HasPermission(string policyId, string permissionName)
        {
            if (_policies.TryGetValue(policyId, out var perms))
            {
                return perms.Contains(permissionName);
            }
            return false;
        }
    }
}
