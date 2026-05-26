using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CommentServices.Queries.GetComments;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.TicketServices.Queries.GetTicket
{
    public class GetTicketService : IGetTicketService
    {
        private readonly IMongoDbContext _mongoDbContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly FileConfiguration _file;
        public GetTicketService(IMongoDbContext mongoDbContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IOptions<FileConfiguration> file)
        {
            _mongoDbContext = mongoDbContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _file = file.Value;
        }

        public GenericResultDto<GetTicketDto> GetTicket(GetTicketInputDto model)
        {
            var result = new GenericResultDto<GetTicketDto>();

            var ticket = _mongoDbContext.Tickets.SingleOrDefault(t => t.Id == model.TicketId);

            if (ticket is null)
            {
                return result.OperationFailed("تیکت یافت نشد");
            }

            //var replies = ticket.Replies.Where(t => t.TicketId == ticket.Id).AsQueryable().ToList();

            //var replies11 = (ticket.Replies ?? new List<TicketReply>())
            //.Where(t => t.TicketId == model.TicketId).ToList();

            var replies = _mongoDbContext.TicketReply.Include(p => p.Asset).Where(p => p.TicketId.Contains(model.TicketId)).ToList();

            var response = replies.Select(r => new RepliesTicketDto
            {
                TicketId = r.TicketId,
                UserId = r.UserId,
                UserName = r.UserName,
                UserRoleId = r.UserRoleId,
                UserRoleName = r.UserRoleName,
                ResponseMessage = r.ResponseMessage,
                Path = r.Asset != null ? _file.ToUri(r.Asset.Path) : null,
                CreatedAt = _gregorianDateToPersian.ToPersianDateTime(r.CreatedAt)
            }).ToList();

            var query = new GetTicketDto
            {
                UserId = ticket.UserId,
                UserName = ticket.UserName,
                UserRoleId = ticket.UserRoleId,
                UserRoleName = ticket.UserRoleName,
                Title = ticket.Title,
                Message = ticket.Message,
                CreatedAt = _gregorianDateToPersian.ToPersianDateTime(ticket.CreatedAt),
                UpdateBy = ticket.UpdateBy,
                UpdateById = ticket.UpdateById,
                Path = ticket.Asset != null ? _file.ToUri(ticket.Asset.Path) : null,
                UpdateAt = _gregorianDateToPersian.ToPersianDateTime(ticket.UpdatedAt),
                Status = ticket.Status.ToString(),
                Priority = ticket.Priority.ToString(),
                Category = ticket.Category.ToString(),
                Replies = response
            };

            return result.OperationSuccessful(query);
        }
    }

    public class GetTicketInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string TicketId { get; set; }
    }

    public class GetTicketDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string CreatedAt { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateById { get; set; }
        public string? UpdateAt { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string Category { get; set; }
        public Uri? Path { get; set; }
        public List<RepliesTicketDto>? Replies { get; set; }
    }

    public class RepliesTicketDto
    {
        public string TicketId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public string ResponseMessage { get; set; }
        public string CreatedAt { get; set; }
        public Uri? Path { get; set; }
    }
}
