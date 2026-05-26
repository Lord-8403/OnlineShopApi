using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.TicketServices.Queries.ReadAll
{
    public class ReadAllTicketsService : IReadAllTicketsService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly FileConfiguration _file;
        public ReadAllTicketsService(IMongoDbContext mongoDbContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IOptions<FileConfiguration> file)
        {
            _mongoContext = mongoDbContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _file = file.Value;
        }

        public GenericResultDto<List<ReadAllTicketsDto>> ReadAllTickets(ReadAllTicketsInputDto filter)
        {
            var result = new GenericResultDto<List<ReadAllTicketsDto>>();

            var queries = _mongoContext.Tickets.Include(p => p.Asset).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.UserId))
            {
                queries = queries.Where(p => p.UserId == filter.UserId);
            }

            if (!string.IsNullOrWhiteSpace(filter.Text))
            {
                queries = queries.Where(p => p.Title.Contains(filter.Text) || p.Message.Contains(filter.Text));
            }

            var fromDateTime = filter.FromDateTime.ToGregorianDateTime();
            if (fromDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreatedAt > fromDateTime.Model);
            }

            var toDateTime = filter.ToDateTime.ToGregorianDateTime();
            if (toDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreatedAt < toDateTime.Model);
            }

            if (filter.Status.HasValue)
            {
                queries = queries.Where(p => (int)p.Status == filter.Status.Value);
            }

            if (filter.Priority.HasValue)
            {
                queries = queries.Where(p => (int)p.Priority == filter.Priority.Value);
            }

            if (filter.Category.HasValue)
            {
                queries = queries.Where(p => (int)p.Category == filter.Category.Value);
            }

            queries = queries.OrderByDescending(p => p.Priority);

            var listQueries = queries.ToList();

            var tickets = listQueries.Select(t => new ReadAllTicketsDto
            {
                TicketId = t.Id,
                UserId = t.UserId,
                UserName = t.UserName,
                UserRoleId = t.UserRoleId,
                UserRoleName = t.UserRoleName,
                Title = t.Title,
                Message = t.Message,
                Path = t.Asset != null ? _file.ToUri(t.Asset.Path) : null,
                CreatedAt = _gregorianDateToPersian.ToPersianDateTime(t.CreatedAt),
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                Category = t.Category.ToString()
            }).ToList();

            return result.OperationSuccessful(tickets);
        }
    }

    public class ReadAllTicketsInputDto
    {
        public string? UserId { get; set; }
        public string? Text { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public int? Category { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
    }

    public class ReadAllTicketsDto
    {
        public string TicketId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string CreatedAt { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string Category { get; set; }
        public Uri? Path { get; set; }
    }
}
