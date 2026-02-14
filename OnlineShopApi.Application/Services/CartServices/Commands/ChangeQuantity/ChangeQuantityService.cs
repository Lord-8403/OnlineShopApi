using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity
{
    public class ChangeQuantityService : IChangeQuantityService
    {
        private readonly IMainContext _mainContext;
        public ChangeQuantityService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto ChangeQuantity(ChangeQuantityInputDto input)
        {
            var operationResult = new GenericResultDto();

            if (input.Quantity < 1)
            {
                return operationResult.OperationFailed("تعداد باید بیشتر از صفر باشد");
            }

            var user = _mainContext.Users.SingleOrDefault(u => u.Id.Equals(input.UserId) && !u.IsDeleted);

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر وجود ندارد");
            }

            var cart = _mainContext.Carts.SingleOrDefault(s => s.UserId == input.UserId && !s.IsDeleted);

            if (cart is null)
            {
                return operationResult.OperationFailed("شما سبد خریدی ندارید");
            }

            var cartItem = _mainContext.CartItems.SingleOrDefault(ci => ci.CartId.Equals(cart.Id) && ci.ProductId.Equals(input.ProductId) && !ci.IsDeleted);

            if (cartItem is null)
            {
                return operationResult.OperationFailed("چنین کالایی در سبد شما نیست");
            }

            var product = _mainContext.Products.SingleOrDefault(p => p.Id.Equals(input.ProductId) && !p.IsDeleted);

            if (product is null)
            {
                _mainContext.CartItems.Remove(cartItem);
                _mainContext.SaveChanges();
                return operationResult.OperationFailed("کالا وجود ندارد");
            }

            if (product.Entity < input.Quantity)
            {
                return operationResult.OperationFailed("موجودی کالا کمتر از درخواست شماست");
            }

            cartItem.Quantity = input.Quantity;

            _mainContext.CartItems.Update(cartItem);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("تعداد محصول در سبد خرید با موفقیت تغییر کرد");
        }
    }
}
