using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart
{
    public class RemoveFromCartService : IRemoveFromCartService
    {
        private readonly IMainContext _mainContext;
        public RemoveFromCartService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto RemoveItem(RemoveFromCartInputDto input)
        {
            var operationResult = new GenericResultDto();
            var cart = _mainContext.Carts.SingleOrDefault(s => s.UserId.Equals(input.UserId) && !s.IsDeleted);

            if (cart is null)
            {
                return operationResult.OperationFailed("سبد خرید وجود ندارد");
            }

            var cartItem = _mainContext.CartItems.SingleOrDefault(p => p.CartId.Equals(cart.Id) && !p.IsDeleted && p.ProductId.Equals(input.ProductId));

            if (cartItem is null)
            {
                return operationResult.OperationFailed("چنین کالایی در سبد شما وجود ندارد");
            }

            _mainContext.CartItems.Remove(cartItem);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("کالا از سبد شما حذف شد");
        }
    }
}
