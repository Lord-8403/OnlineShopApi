using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission
{
    public class SetPermissionService : ISetPermissionService
    {
        private readonly IMainContext _mainContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public SetPermissionService(IMainContext mainContext, IJwtTokenGenerator jwtTokenGenerator)
        {
            _mainContext = mainContext;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public GenericResultDto Set(SetPermissionInputDto ids)
        {
            var operationResult = new GenericResultDto();

            var role = _mainContext.Roles
                .SingleOrDefault(s => s.Id == ids.RoleId && !s.IsDeleted);

            if (role.RoleName == "Admin")
            {
                return operationResult.OperationFailed("شما نمیتوانید مجوز های ادمین را تغییر دهید");
            }

            if (role is null)
                return operationResult.OperationFailed("چنین نقشی وجود ندارد");

            var validPermissions = ids.PermissionsId
                .Where(p => Enum.IsDefined(typeof(PermissionsEnum), p))
                .ToList();

            var existPermissionIds = _mainContext.RoleInPermissions
                .Where(x => x.RoleId == ids.RoleId)
                .Select(i => i.PermissionId)
                .ToList();

            var newPermissions = validPermissions
                .Where(p => !existPermissionIds.Contains(p))
                .Select(p => new RoleInPermission
                {
                    RoleId = ids.RoleId,
                    PermissionId = p
                })
                .ToList();

            _mainContext.RoleInPermissions.AddRange(newPermissions);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("مجوز ها اضافه شدند");
        }

        public GenericResultDto Update(SetPermissionInputDto ids)
        {
            var operationResult = new GenericResultDto();

            var role = _mainContext.Roles
                .SingleOrDefault(s => s.Id == ids.RoleId && !s.IsDeleted);

            if (role.RoleName == "Admin")
            {
                return operationResult.OperationFailed("شما نمیتوانید مجوز های ادمین را تغییر دهید");
            }

            if (role is null)
                return operationResult.OperationFailed("چنین نقشی وجود ندارد");

            var oldPermissions = _mainContext.RoleInPermissions.Where(p => role.Id.Contains(p.RoleId)).AsQueryable();

            _mainContext.RoleInPermissions.RemoveRange(oldPermissions);

            var currentPermissions = ids.PermissionsId
                .Where(p => Enum.IsDefined(typeof(PermissionsEnum), p))
                .ToList();

            var newPermissions = currentPermissions
                .Select(p => new RoleInPermission
                {
                    RoleId = ids.RoleId,
                    PermissionId = p
                })
                .ToList();

            _mainContext.RoleInPermissions.AddRange(newPermissions);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("مجوز ها تغییر کردند");
        }
    }
}
