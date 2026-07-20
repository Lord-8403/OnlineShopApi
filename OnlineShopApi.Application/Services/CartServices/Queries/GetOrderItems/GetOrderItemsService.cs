using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Queries.GetOrderItems
{
    public class GetOrderItemsService : IGetOrderItemsService
    {
        private readonly IMainContext _mainContext;
        public GetOrderItemsService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<GetOrderItemsDto>> Get(GetOrderItemsInputDto input)
        {
            var result = new GenericResultDto<List<GetOrderItemsDto>>();

            var items = _mainContext.OrderItems.Where(oi => oi.OrderId == input.OrderId)
                .Select(o => new GetOrderItemsDto
                {
                    ProductId = o.Product.Id,
                    ProductName = o.Product.Name,
                    Quantity = o.Quantity,
                    UnitPrice = o.UnitPrice
                })
                .ToList();

            if (!items.Any())
            {
                return result.OperationFailed("سبد شما خالی میباشد");
            }

            return result.OperationSuccessful(items);
        }
    }

    public class GetOrderItemsInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string OrderId { get; set; }
    }

    public class GetOrderItemsDto
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ProductName { get; set; }
    }
}
