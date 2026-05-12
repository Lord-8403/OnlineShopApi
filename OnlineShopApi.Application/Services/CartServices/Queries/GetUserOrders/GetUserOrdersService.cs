using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Queries.GetPayStatus
{
    public class GetUserOrdersService : IGetUserOrdersService
    {
        private readonly IMainContext _mainContext;
        public GetUserOrdersService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<GetUserOrdersDto>> Get(GetUserOrdersInputDto input)
        {
            var result = new GenericResultDto<List<GetUserOrdersDto>>();

            var orders = _mainContext.Orders
                .Where(o => o.UserId == input.UserId)
                .Select(o => new GetUserOrdersDto
                {
                    OrderId = o.Id,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreationTime = o.CreationTime
                })
                .ToList();

            if (!orders.Any())
            {
                return result.OperationFailed("شما تا کنون سفارشی نداشتید");
            }

            return result.OperationSuccessful(orders);
        }
    }

    public class GetUserOrdersInputDto
    {
        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [RegularExpression(@"\S+", ErrorMessage = "شناسه کاربر نمی‌تواند فقط شامل فاصله یا خالی باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }
    }

    public class GetUserOrdersDto
    {
        public string OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public PayStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
