using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Abstractions;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;

namespace OnlineShopApi.Application.Services.CartServices.Commands.AddToCart
{
    public class AddToCartService : IAddToCartService
    {
        private readonly IMainContext _context;
        private readonly FileConfiguration _file;
        public AddToCartService(IMainContext context,
            IOptions<FileConfiguration> file)
        {
            _context = context;
            _file = file.Value;
        }

        public GenericResultDto AddToCart(AddToCartInputDto model)
        {
            var operationResult = new GenericResultDto();

            if (model.Quantity <= 0)
            {
                return operationResult.OperationFailed("لطفا تعداد بیشتر از صفر وارد کنید");

            }

            var user = _context.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if (user is null)
            {
                return operationResult.OperationFailed("کاربر پیدا نشد");
            }

            var cart = _context.Carts.SingleOrDefault(c => c.UserId == model.UserId);

            if (cart is null)
            {
                cart = new Cart
                {
                    UserId = model.UserId,
                    CartItems = new List<CartItem>()
                };
                _context.Carts.Add(cart);
            }

            if (cart.IsDeleted)
            {
                cart.IsDeleted = false;
            }

            var product = _context.Products.Include(a => a.Asset).SingleOrDefault(p => p.Id.Equals(model.ProductId) && !p.IsDeleted);

            if (product is null)
            {
                return operationResult.OperationFailed("کالا موجود نیست.");
            }

            if (!product.IsPublished)
            {
                return operationResult.OperationFailed("کالا در وضعیت عمومی قرار ندارد.");
            }

            if (product.Entity < model.Quantity)
            {
                return operationResult.OperationFailed("موجودی کالا کمتر از درخواست شماست");
            }

            var cartItem = _context.CartItems.SingleOrDefault(s => s.ProductId == model.ProductId && !s.IsDeleted && s.CartId == cart.Id);

            decimal price = product.Price;

            if (product.PADD != product.Price && product.Discount != 0)
            {
                price = product.PADD;
            }

            if (cartItem is null)
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = model.Quantity,
                    UnitPrice = price,
                    ProductName = product.Name,
                    Path = product.Asset != null ? _file.ToUri(product.Asset.Path) : null
                };

                _context.CartItems.Add(cartItem);
            }
            else
            {
                return operationResult.OperationFailed("کالا قبلا به سبد شما اضافه شده");
            }

            _context.SaveChanges();

            return operationResult.OperationSuccessful("کالا به سبد خرید اضافه شد");
        }
    }
}

