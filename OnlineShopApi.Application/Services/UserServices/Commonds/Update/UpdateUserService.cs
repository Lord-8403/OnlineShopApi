using Microsoft.IdentityModel.Abstractions;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.UserServices.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.UserServices.Commonds.Update
{
    public class UpdateUserService : IUpdateUserService
    {
        private readonly IMainContext _mainContext;
        public UpdateUserService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto UpdateUser(UpdateUserInputDto model)
        {
            var operationResult = new GenericResultDto();

            var user = _mainContext.Users.SingleOrDefault(u => u.Id.Equals(model.UserId));

            var role = _mainContext.Roles.SingleOrDefault(r => r.Id == model.RoleId);

            if (role is null)
            {
                return operationResult.OperationFailed("چنین نقشی وجود ندارد");
            }

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر پیدا نشد");
            }

            var currentEmailUser = _mainContext.Users.SingleOrDefault(cu => cu.Id != model.UserId && cu.Email == model.Email);
            var currentPhoneUser = _mainContext.Users.SingleOrDefault(cu => cu.Id != model.UserId && cu.Phone == model.Phone);

            if (currentEmailUser is not null)
            {
                operationResult.OperationFailed("ایمیل تکراری می باشد");
            }

            if (currentPhoneUser is not null)
            {
                operationResult.OperationFailed("شماره تلفن تکراری می باشد");
            }

            var userInRole = _mainContext.UserInRoles.SingleOrDefault(r => r.UserId == model.UserId);

            if(userInRole is null)
            {
                return operationResult.OperationFailed("not found");
            }

            user.Name = model.Name;
            user.Email = model.Email;
            user.Phone = model.Phone;
            //user.AssetId = model.AssetId;
            user.Role = role.RoleName;
            userInRole.RoleId = model.RoleId;

            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("تغییر انجام شد");
        }
    }
}
