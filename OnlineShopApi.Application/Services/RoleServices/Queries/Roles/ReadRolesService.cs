using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.RoleServices.Queries.Roles
{
    public class ReadRolesService : IReadRolesService
    {
        private readonly IMainContext _mainContext;
        public ReadRolesService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<ReadRolesDto>> ReadRoles2()
        {
            var result = new GenericResultDto<List<ReadRolesDto>>();

            var roles = _mainContext.Roles.ToList();

            var roleIds = roles.Select(r => r.Id).ToList();

            var rolePermissions = _mainContext.RoleInPermissions
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(s => s.PermissionId)
                .ToList();

            if (!roles.Any())
            {
                return result.OperationFailed("Role not found!!!!");
            }

            var rolesDto = roles.Select(r => new ReadRolesDto
            {
                RoleId = r.Id,
                Name = r.RoleName,
                IsAdmin = r.IsAdmin,
                PermissionId = rolePermissions
            }).ToList();

            return result.OperationSuccessful(rolesDto);
        }

        public GenericResultDto<List<ReadRolesDto>> ReadRoles()
        {
            var result = new GenericResultDto<List<ReadRolesDto>>();

            var roles = _mainContext.Roles.ToList();

            if (!roles.Any())
                return result.OperationFailed("Role not found!!!!");

            var roleIds = roles.Select(r => r.Id).ToList();

            var rolePermissions = _mainContext.RoleInPermissions
                .Where(rp => roleIds.Contains(rp.RoleId))
                .ToList();

            var rolesDto = roles.Select(r => new ReadRolesDto
            {
                RoleId = r.Id,
                Name = r.RoleName,
                IsAdmin = r.IsAdmin,
                PermissionId = rolePermissions
                    .Where(rp => rp.RoleId == r.Id)
                    .Select(rp => rp.PermissionId)
                    .ToList()
            }).ToList();

            return result.OperationSuccessful(rolesDto);
        }
    }

    public class ReadRolesDto
    {
        public string? RoleId { get; set; }
        public string? Name { get; set; }
        public bool IsAdmin { get; set; }
        public List<int?> PermissionId { get; set; }
    }
}
