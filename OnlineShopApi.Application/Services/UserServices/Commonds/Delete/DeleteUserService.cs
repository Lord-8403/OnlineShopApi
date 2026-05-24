using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.UserServices.Commonds.Delete
{
    public class DeleteUserService : IDeleteUserService
    {
        private readonly IMainContext _mainContext;
        public DeleteUserService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto DeleteUser(string id)
        {
            var operationResult = new GenericResultDto();
            var user = _mainContext.Users.SingleOrDefault(p => p.Id.Equals(id));
            var isCartExist = _mainContext.Carts.SingleOrDefault(c => c.UserId == id);

            if (isCartExist is not null)
            {
                isCartExist.IsDeleted = true;
                isCartExist.DeletionTime = DateTime.Now;
            }

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر وجود ندارد");
            }

            user.IsActive = false;
            user.IsDeleted = true;
            user.DeletionTime = DateTime.Now;

            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("کاربر حذف شد");
        }
    }
}
