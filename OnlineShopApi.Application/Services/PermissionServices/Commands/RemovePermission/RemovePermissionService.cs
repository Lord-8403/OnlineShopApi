using Microsoft.AspNetCore.Authentication;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.PermissionServices.Commands.RemovePermission
{
    public class RemovePermissionService : IRemovePermissionService
    {
        private readonly IMainContext _mainContext;
        public RemovePermissionService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Remove(RemovePermissionInputDto ids)
        {
            var operationResult = new GenericResultDto();

            var role = _mainContext.Roles.SingleOrDefault(s => s.Id == ids.RoleId && !s.IsDeleted);

            if (role is null)
            {
                return operationResult.OperationFailed("چنین نقشی وجود ندارد");
            }

            //var permissions = _mainContext.Permissions.Where(p => ids.PermissionsId.Contains(p.Id)).ToList();
            var permissions = ids.PermissionsId.Where(p => Enum.IsDefined(typeof(PermissionsEnum), p)).ToList();

            var permissions2 = Enum.GetValues(typeof(PermissionsEnum));

            if (!permissions.Any())
            {
                return operationResult.OperationFailed("مجوزی پیدا نشد");
            }

            var rolePermissions = _mainContext.RoleInPermissions
                .Where(x => x.RoleId == role.Id && ids.PermissionsId.Contains((int)x.PermissionId))
                .ToList();

            _mainContext.RoleInPermissions.RemoveRange(rolePermissions);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("مجوز ها برداشته شد");
        }
    }

    public class RemovePermissionInputDto
    {
        public string? RoleId { get; set; }
        public List<int>? PermissionsId { get; set; }
    }
}
