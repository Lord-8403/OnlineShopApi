using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Auth.LogoutService
{
    public class LogoutService : ILogoutService
    {
        private readonly IMainContext _mainContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public LogoutService(IMainContext mainContext, IJwtTokenGenerator jwtTokenGenerator)
        {
            _mainContext = mainContext;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public GenericResultDto Logout(LogoutInputDto model)
        {
            var operationResult = new GenericResultDto();
            var user = _mainContext.Users.SingleOrDefault(s => s.Id == model.UserId && !s.IsDeleted);

            if (user is null)
            {
                return operationResult.OperationFailed("user not found");
            }

            user.RefreshToken = null;
            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful();
        }
    }
}
