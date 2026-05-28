using Microsoft.Extensions.Caching.Memory;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;

namespace OnlineShopApi.Application.Services.Security.Cache
{
    public class RolePermissionCache : IRolePermissionCache
    {
        private readonly IMemoryCache _memoryCache;
        private const string CACHE_KEY = "RolePermissions";
        private static readonly TimeSpan CACHE_DURATION = TimeSpan.FromMinutes(60);

        public RolePermissionCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void Load(Dictionary<string, HashSet<string>> rolePermissions)
        {
            _memoryCache.Set(CACHE_KEY, rolePermissions, CACHE_DURATION);
        }

        public bool HasPermission(string roleId, string permissionId)
        {
            if (!_memoryCache.TryGetValue(CACHE_KEY, out Dictionary<string, HashSet<string>> rolePermissions))
            {
                return false;
            }

            if (rolePermissions.TryGetValue(roleId, out var permissions))
            {
                return permissions.Contains(permissionId);
            }
            return false;
        }

        public Dictionary<string, HashSet<string>> GetAll()
        {
            if (_memoryCache.TryGetValue(CACHE_KEY, out Dictionary<string, HashSet<string>> rolePermissions))
            {
                return rolePermissions;
            }
            return new Dictionary<string, HashSet<string>>();
        }

        public void ClearCache()
        {
            _memoryCache.Remove(CACHE_KEY);
        }

        public void RefreshCache(Dictionary<string, HashSet<string>> newRolePermissions)
        {
            ClearCache();
            Load(newRolePermissions);
        }
    }
}