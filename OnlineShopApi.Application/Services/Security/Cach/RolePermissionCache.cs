using Microsoft.Extensions.Caching.Memory;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;

namespace OnlineShopApi.Application.Services.Security.Cache
{
    public class RolePermissionCache : IRolePermissionCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IRolePermissionRepository _repository; // ← مستقیم برمیگردیم

        private const string KEY_PREFIX = "role_perms_";                          // ← اضافه کن
        private static readonly TimeSpan CACHE_DURATION = TimeSpan.FromMinutes(60); // ← اضافه کن


        public RolePermissionCache(IMemoryCache memoryCache, IRolePermissionRepository repository)
        {
            _memoryCache = memoryCache;
            _repository = repository;
        }

        public bool HasPermission(string roleId, string permissionId)
        {
            if (string.IsNullOrEmpty(roleId) || string.IsNullOrEmpty(permissionId))
                return false;

            var key = KEY_PREFIX + roleId;

            if (!_memoryCache.TryGetValue(key, out HashSet<string> permissions))
            {
                permissions = _repository.GetPermissionsByRoleId(roleId);
                permissions ??= new HashSet<string>();
                _memoryCache.Set(key, permissions, CACHE_DURATION);
            }

            return permissions.Contains(permissionId);
        }

        public void InvalidateRole(string roleId)
        {
            if (string.IsNullOrEmpty(roleId)) return;
            _memoryCache.Remove(KEY_PREFIX + roleId);
        }

        public void RefreshRole(string roleId, HashSet<string> newPermissions)
        {
            if (string.IsNullOrEmpty(roleId)) return;

            var key = KEY_PREFIX + roleId;
            _memoryCache.Set(key, newPermissions ?? new HashSet<string>(), CACHE_DURATION);
        }

        public void Load(Dictionary<string, HashSet<string>> rolePermissions)
        {
            if (rolePermissions == null) return;

            foreach (var kvp in rolePermissions)
            {
                var key = KEY_PREFIX + kvp.Key;
                _memoryCache.Set(key, kvp.Value ?? new HashSet<string>(), CACHE_DURATION);
            }
        }

        public void RefreshCache(Dictionary<string, HashSet<string>> newRolePermissions)
        {
            if (newRolePermissions == null) return;

            foreach (var kvp in newRolePermissions)
            {
                RefreshRole(kvp.Key, kvp.Value);
            }
        }
    }
}