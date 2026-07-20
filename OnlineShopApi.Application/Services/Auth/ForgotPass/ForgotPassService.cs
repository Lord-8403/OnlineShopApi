using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Auth.ForgotPass
{
    public class ForgotPassService : IForgotPassService
    {
        private readonly IMainContext _mainContext;
        private readonly IPasswordHasher _passwordHasher;
        public ForgotPassService(IMainContext mainContext, IPasswordHasher passwordHasher)
        {
            _mainContext = mainContext;
            _passwordHasher = passwordHasher;
        }

        public GenericResultDto ForgotPass(ForgotPassInputDto model)
        {
            var result = new GenericResultDto();

            var user = _mainContext.Users.SingleOrDefault(u => u.Name == model.UserName ||
            u.Email == model.UserName &&
            !u.IsDeleted &&
            u.IsActive);

            if (user is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            var newPass = _passwordHasher.HashPassword(model.NewPass);

            user.Password = newPass;

            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("رمز جدید ثبت شد");
        }
    }

    public class ForgotPassInputDto
    {
        public string UserName { get; set; }
        public string NewPass { get; set; }
    }
}
