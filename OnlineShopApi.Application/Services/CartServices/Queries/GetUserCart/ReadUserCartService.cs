using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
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
        private readonly FileConfiguration _file;
        public ReadUserCartService(IMainContext mainContext,
            IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public ReadUserCartOutputDto ReadUserCart(ReadUserCartInputDto id)
        {
            var userExist = _mainContext.Users.SingleOrDefault(s => s.Id == id.UserId && !s.IsDeleted);

            if (userExist is null)
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "کاربر وجود ندارد"
                };
            }

            var cartExist = _mainContext.Carts.SingleOrDefault(s => s.UserId == id.UserId && !s.IsDeleted);

            if (cartExist is null)
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "سبد خریدی برای شما وجود ندارد"
                };
            }

            var CartItems = _mainContext.CartItems.Where(s => s.CartId == cartExist.Id && !s.IsDeleted).AsQueryable().ToList();

            if (!CartItems.Any())
            {
                return new ReadUserCartOutputDto
                {
                    IsExist = false,
                    Message = "سبد خرید خالی می باشد"
                };
            }

            decimal totalAmount = 0;

            foreach (var item in CartItems)
            {
                totalAmount += item.UnitPrice * item.Quantity;
            }

            //decimal totalAmount = CartItems.Sum(i => i.UnitPrice * i.Quantity);

            var result = CartItems.Select(p => new ReadUserCartDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductPrice = p.UnitPrice,
                Quantity = p.Quantity,
                Path = p.Path != null ? p.Path : null,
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
