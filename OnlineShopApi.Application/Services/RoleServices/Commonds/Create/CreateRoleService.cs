using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.RoleServices.Commonds.Create
{
    public class CreateRoleService : ICreateRoleService
    {
        private readonly IMainContext _mainContext;
        public CreateRoleService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto CreateRole(CreateRoleInputDto role)
        {
            var operationResult = new GenericResultDto();

            var isExist = _mainContext.Roles.SingleOrDefault(s => s.RoleName == role.RoleName);

            if (isExist is not null)
            {
                return operationResult.OperationFailed("نقش تکراریست");
            }

            var newRole = new Role
            {
                RoleName = role.RoleName,
                IsAdmin = role.IsAdmin
            };

            _mainContext.Roles.Add(newRole);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("نقش اضافه شد");
        }
    }
}
