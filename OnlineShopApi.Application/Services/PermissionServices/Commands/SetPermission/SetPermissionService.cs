using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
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

        public AuthenticationResultDto Set(SetPermissionInputDto ids)
        {
            var operationResult = new AuthenticationResultDto();
            
            var role = _mainContext.Roles.SingleOrDefault(s => s.Id == ids.RoleId && !s.IsDeleted);

            if (role is null)
            {
                return operationResult.OperationFailed("چنین نقشی وجود ندارد");
            }

            var permissions = _mainContext.Permissions.Where(p => !p.IsDeleted && ids.PermissionsId.Contains(p.Id)).ToList();

            if (!permissions.Any())
            {
                return operationResult.OperationFailed("مجوزی پیدا نشد");
            }

            var existPermissionIds = _mainContext.RoleInPermissions.Where(x => x.RoleId == role.Id).Select(i => i.PermissionId).ToList();

            var newPermissions = permissions.Where(p => !existPermissionIds.Contains(p.Id))
                .Select(p => new RoleInPermission
                {
                    RoleId = ids.RoleId,
                    PermissionId = p.Id
                })
                .ToList();

            _mainContext.RoleInPermissions.AddRange(newPermissions);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("مجوز ها اضافه شدند");
        }
    }
}
