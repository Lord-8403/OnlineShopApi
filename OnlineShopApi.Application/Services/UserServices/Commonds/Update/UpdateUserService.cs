using Microsoft.IdentityModel.Abstractions;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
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

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر پیدا نشد");
            }

            var currentNameUser = _mainContext.Users.SingleOrDefault(cu => cu.Id != model.UserId && cu.Name == model.Name);
            var currentEmailUser = _mainContext.Users.SingleOrDefault(cu => cu.Id != model.UserId && cu.Email == model.Email);
            var currentPhoneUser = _mainContext.Users.SingleOrDefault(cu => cu.Id != model.UserId && cu.Phone == model.Phone);

            if (currentNameUser is not null)
            {
                operationResult.OperationFailed("این نام قبلا استفاده شده");
            }

            if(currentEmailUser is not null)
            {
                operationResult.OperationFailed("ایمیل تکراری می باشد");
            }

            if(currentPhoneUser is not null)
            {
                operationResult.OperationFailed("شماره تلفن تکراری می باشد");
            }

            user.Name = model.Name;
            user.Password = model.Password;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.Role = model.Role;

            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("تغییر انجام شد");
        }
    }
}
