using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Commands.UpdateOrderStatus
{
    public class UpdateOrderStatusService : IUpdateOrderStatusService
    {
        private readonly IMainContext _mainContext;
        public UpdateOrderStatusService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto UpdateOrderStatus(UpdateOrderStatusInputDto model)
        {
            var result = new GenericResultDto();

            var order = _mainContext.Orders.SingleOrDefault(o => o.Id == model.OrderId);

            if (order is null)
            {
                return result.OperationFailed("سفارشی با این شناسه پیدا نشد");
            }

            order.Status = model.NewStatus;

            _mainContext.Orders.Update(order);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("وضعیت سفارش تغییر یافت");
        }
    }

    public class UpdateOrderStatusInputDto
    {
        public string OrderId { get; set; }
        public PayStatus NewStatus { get; set; }
    }
}
