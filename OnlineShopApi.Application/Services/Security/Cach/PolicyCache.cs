using Microsoft.Extensions.Caching.Memory;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Security.Cache
{
    public class PolicyCache : IPolicyCache
    {
        private readonly IMemoryCache _memoryCache;
        private const string CACHE_KEY = "UserPolicies";
        private static readonly TimeSpan CACHE_DURATION = TimeSpan.FromMinutes(30);

        public PolicyCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void Load(Dictionary<string, HashSet<string>> policies)
        {
            _memoryCache.Set(CACHE_KEY, policies, CACHE_DURATION);
        }

        public async Task LoadAsync(Dictionary<string, HashSet<string>> policies)
        {
            await Task.Run(() => _memoryCache.Set(CACHE_KEY, policies, CACHE_DURATION));
        }

        public bool HasPermission(string userId, string permissionName)
        {
            if (!_memoryCache.TryGetValue(CACHE_KEY, out Dictionary<string, HashSet<string>> policies))
            {
                return false;
            }

            if (policies.TryGetValue(userId, out var perms))
            {
                return perms.Contains(permissionName);
            }
            return false;
        }

        public Dictionary<string, HashSet<string>> GetAll()
        {
            if (_memoryCache.TryGetValue(CACHE_KEY, out Dictionary<string, HashSet<string>> policies))
            {
                return policies;
            }
            return new Dictionary<string, HashSet<string>>();
        }

        public void ClearCache()
        {
            _memoryCache.Remove(CACHE_KEY);
        }

        public void RefreshCache(Dictionary<string, HashSet<string>> newPolicies)
        {
            ClearCache();
            Load(newPolicies);
        }
    }
}