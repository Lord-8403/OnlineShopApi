using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Extensions;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart
{
    public class ReadUserCartService : IReadUserCartService
    {
        private readonly IMainContext _mainContext;
        public ReadUserCartService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public ReadUserCartOutputDto ReadUserCart(string userId)
        {
            var userExist = _mainContext.Users.SingleOrDefault(s => s.Id == userId && !s.IsDeleted);

            if (userExist is null)
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "کاربر وجود ندارد"
                };
            }

            var cartExist = _mainContext.Carts.SingleOrDefault(s => s.UserId == userId && !s.IsDeleted);

            if (cartExist is null)
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "سبد خریدی برای شما وجود ندارد"
                };
            }

            var CartItems = _mainContext.CartItems.Where(s => s.CartId == cartExist.Id && !s.IsDeleted).AsQueryable();

            if (!CartItems.Any())
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "سبد خرید خالی می باشد"
                };
            }

            int totalAmount = 0;

            foreach (var item in CartItems)
            {
                totalAmount += item.UnitPrice * item.Quantity;
            }

            var result = CartItems.Select(p => new ReadUserCartDto
            {
                productId = p.ProductId,
                ProductName = p.ProductName,
                ProductPrice = p.UnitPrice,
                Quantity = p.Quantity,
                CartItemId = p.Id
            }).ToList();

            return new ReadUserCartOutputDto
            {
                IsExist = true,
                Carts = result,
                Message = totalAmount.ToString(),
                CartId = cartExist.Id
            };
        }
    }
}
