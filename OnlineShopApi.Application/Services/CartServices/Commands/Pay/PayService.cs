using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.UserServices.Queries.Read;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Commands.Pay
{
    public class PayService : IPayService
    {
        private readonly IMainContext _mainContext;
        public PayService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Pay(PayInputDto model)
        {
            var operationResult = new GenericResultDto();

            try
            {
                var user = _mainContext.Users.SingleOrDefault(s => s.Id.Equals(model.UserId) && !s.IsDeleted);

                if (user is null)
                {
                    return operationResult.OperationFailed("کاربر وجود ندارد");
                }

                var cart = _mainContext.Carts.SingleOrDefault(c => c.UserId == model.UserId && !c.IsDeleted);

                if (cart is null)
                {
                    return operationResult.OperationFailed("سبد خرید پیدا نشد.");
                }

                decimal totalAmount = 0;

                var cartItems = _mainContext.CartItems.Where(s => s.CartId.Equals(cart.Id) && !s.IsDeleted).ToList();

                if (!cartItems.Any())
                {
                    return operationResult.OperationFailed("سبد خرید شما خالیست");
                }

                int isNotExistProducts = 0;
                int productEntities = 0;

                foreach (var item in cartItems)
                {
                    var product = _mainContext.Products.FirstOrDefault(p => p.Id == item.ProductId && !p.IsDeleted);

                    if (product is null)
                    {
                        _mainContext.CartItems.Remove(item);
                        isNotExistProducts++;
                        continue;
                    }

                    if (product.Entity < item.Quantity)
                    {
                        _mainContext.CartItems.Remove(item);
                        productEntities++;
                        continue;
                    }
                }

                if (isNotExistProducts > 0)
                {
                    return operationResult.OperationFailed($"{isNotExistProducts} کالا موجود نبود");
                }

                if (productEntities > 0)
                {
                    return operationResult.OperationFailed($"{productEntities} کالا تعداد کافی نداشت");
                }

                if (!cartItems.Any())
                {
                    return operationResult.OperationFailed("هیچ کالای قابل خریدی در سبد وجود ندارد");
                }

                var order = new Order
                {
                    UserId = user.Id,
                    Status = PayStatus.Start,
                    TotalAmount = 0
                };

                _mainContext.Orders.Add(order);

                order.Status = PayStatus.InProcess;

                var validCartItems = cartItems.Where(item => _mainContext.Products.Any(p => p.Id == item.ProductId && !p.IsDeleted && p.Entity >= item.Quantity)).ToList();

                var productIds = validCartItems.Select(ci => ci.ProductId).ToList();

                var products = _mainContext.Products.Where(p => productIds.Contains(p.Id) && !p.IsDeleted).ToDictionary(p => p.Id);

                foreach (var item in validCartItems)
                {
                    var product = products[item.ProductId];

                    product.Entity -= item.Quantity;

                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        ProductName = product.Name,
                        UnitPrice = item.UnitPrice
                    };

                    totalAmount += item.UnitPrice * item.Quantity;
                    _mainContext.OrderItems.Add(orderItem);
                }

                order.TotalAmount = totalAmount;
                order.Status = PayStatus.AwaitingStoreApproval;

                cart.IsDeleted = true;
                cart.DeletionTime = DateTime.Now;

                _mainContext.CartItems.RemoveRange(cartItems);
                _mainContext.Carts.Update(cart);

                _mainContext.SaveChanges();

                return operationResult.OperationSuccessful($"پرداخت با موفقیت انجام شد. مبلغ کل: {totalAmount}");
            }
            catch (Exception ex)
            {
                return operationResult.OperationFailed($"پرداخت با خطا مواجه شد: {ex.Message}");
            }
        }
    }
}
