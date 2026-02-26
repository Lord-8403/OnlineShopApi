using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IPolicyCache
    {
        void Load(Dictionary<string, HashSet<string>> policies);
        bool HasPermission(string policyId, string permissionName);
    }
}
