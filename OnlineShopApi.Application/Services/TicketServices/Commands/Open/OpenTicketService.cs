using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.TicketServices.Commands.Open
{
    public class OpenTicketService : IOpenTicketService
    {
        private readonly IMainContext _mainContext;
        private readonly IMongoDbContext _mongoDbContext;
        public OpenTicketService(IMainContext mainContext,
            IMongoDbContext mongoDbContext)
        {
            _mainContext = mainContext;
            _mongoDbContext = mongoDbContext;
        }

        public GenericResultDto Open(OpenTicketInputDto model)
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

            var priority = TicketPriority.Low;

            if (model.Category == TicketCategory.Account)
            {
                priority = TicketPriority.Urgent;
            }
            else if (model.Category == TicketCategory.Order)
            {
                priority = TicketPriority.Urgent;
            }
            else if (model.Category == TicketCategory.Payment)
            {
                priority = TicketPriority.Urgent;
            }
            else if (model.Category == TicketCategory.NotActive)
            {
                priority = TicketPriority.High;
            }
            else if (model.Category == TicketCategory.Product)
            {
                priority = TicketPriority.Low;
            }
            else
            {
                priority = TicketPriority.Medium;
            }

            if (role.RoleName == "Admin")
            {
                priority = TicketPriority.Urgent;
            }

            var newTicket = new Tickets
            {
                UserId = model.UserId,
                UserName = currentUser.Name,
                UserRoleId = role.Id,
                UserRoleName = role.RoleName,
                Title = model.Title,
                Message = model.Message ?? "Message",
                AssetId = model.AssetId ?? "AssetId",
                Status = TicketStatus.Open,
                Priority = priority,
                Category = model.Category
            };

            _mongoDbContext.Tickets.Add(newTicket);
            _mongoDbContext.SaveChanges();

            return result.OperationSuccessful("تیکت شما ثبت شد");
        }
    }

    public class OpenTicketInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "عنوان الزامی است")]
        [MaxLength(100, ErrorMessage = "حداکثر 100 کاراکتر")]
        public string Title { get; set; }

        [MaxLength(2000, ErrorMessage = "پیام شما حداکثر 2000 کاراکتر می‌تواند باشد")]
        public string Message { get; set; }

        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? AssetId { get; set; }
        public TicketCategory Category { get; set; } = TicketCategory.Other;
    }
}
