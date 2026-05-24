using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.TicketServices.Commands.Response
{
    public class ResponseTicketService : IResponseTicketService
    {
        private readonly IMainContext _mainContext;
        private readonly IMongoDbContext _mongoContext;
        public ResponseTicketService(IMainContext mainContext, IMongoDbContext mongoContext)
        {
            _mainContext = mainContext;
            _mongoContext = mongoContext;
        }

        public GenericResultDto Response(ResponseTicketInputDto model)
        {
            var result = new GenericResultDto();

            var currentUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId &&
            u.IsActive &&
            !u.IsDeleted);

            if (currentUser is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            var userRole = _mainContext.UserInRoles.First(s => s.UserId == model.UserId);

            if (userRole is null)
            {
                return result.OperationFailed("کاربر نقشی ندارد");
            }

            var role = _mainContext.Roles.SingleOrDefault(r => r.Id == userRole.RoleId);

            if (role is null)
            {
                return result.OperationFailed("چنین نقشی وجود ندارد");
            }

            if (!role.IsAdmin)
            {
                return result.OperationFailed("شما نمیتوانید به تیکت ها پاسخ دهید");
            }

            var currentTicket = _mongoContext.Tickets.SingleOrDefault(t => t.Id == model.TicketId);

            if (currentTicket is null)
            {
                return result.OperationFailed("تیکت پیدا نشد");
            }

            var newResponse = new TicketReply
            {
                TicketId = currentTicket.Id,
                UserId = currentUser.Id,
                UserName = currentUser.Name,
                UserRoleId = role.Id,
                UserRoleName = role.RoleName,
                ResponseMessage = model.ResponseMessage,
                AssetId = model.AssetId ?? "AssetId"
            };

            _mongoContext.TicketReply.Add(newResponse);
            _mongoContext.SaveChanges();

            return result.OperationSuccessful("پاسخ شما ثبت شد");
        }
    }

    public class ResponseTicketInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string TicketId { get; set; }

        [Required(ErrorMessage = "متن پاسخ الزامی است")]
        [MaxLength(2000, ErrorMessage = "پیام شما حداکثر 2000 کاراکتر می‌تواند باشد")]
        public string ResponseMessage { get; set; }
        public string? AssetId { get; set; }
    }
}
