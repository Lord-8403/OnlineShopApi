using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Pagination;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CartServices.Queries.ReadAllOrders
{
    public class ReadAllOrdersService : IReadAllOrdersService
    {
        private readonly IMainContext _mainContext;
        public ReadAllOrdersService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<ReadAllOrdersOutputDto> Orders(ReadAllOrdersInputDto filter)
        {
            var result = new GenericResultDto<ReadAllOrdersOutputDto>();

            var orders = _mainContext.Orders.Include(o => o.User).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SearchNameOrEmail))
            {
                orders = orders.Where(f => f.User.Name == filter.SearchNameOrEmail || f.User.Email == filter.SearchNameOrEmail);
            }

            var FromDateTime = filter.FromDateTime.ToGregorianDateTime();
            if (FromDateTime.IsSuccess)
            {
                orders = orders.Where(v => v.CreationTime > FromDateTime.Model);
            }

            var ToDateTime = filter.ToDateTime.ToGregorianDateTime();
            if (ToDateTime.IsSuccess)
            {
                orders = orders.Where(v => v.CreationTime < ToDateTime.Model);
            }

            orders = orders.OrderByDescending(p => p.CreationTime);

            orders = orders.ToPaged(filter.PageNumber, filter.PageSize, out int RowsCount, out int PageStartRow);

            var dtos = orders.Select(o => new ReadAllOrdersDto
            {
                UserId = o.User.Id,
                UserName = o.User.Name,
                OrderId = o.Id,
                TotalAmount = o.TotalAmount,
                CreationTime = o.CreationTime,
                Status = o.Status
            }).ToList();

            var query = new ReadAllOrdersOutputDto
            {
                Orders = dtos,
                Filters = filter,
                RowsCount = RowsCount,
                PageStartRow = PageStartRow
            };

            return result.OperationSuccessful(query);
        }
    }

    public class ReadAllOrdersInputDto
    {
        public string? SearchNameOrEmail { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ReadAllOrdersDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public PayStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
    }

    public class ReadAllOrdersOutputDto
    {
        public List<ReadAllOrdersDto>? Orders { get; set; }
        public ReadAllOrdersInputDto? Filters { get; set; }
        public int PageStartRow { get; set; }
        public int RowsCount { get; set; }
    }
}
