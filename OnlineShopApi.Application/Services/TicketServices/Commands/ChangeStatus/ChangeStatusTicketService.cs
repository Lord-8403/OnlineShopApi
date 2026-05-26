using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.TicketServices.Commands.ChangeStatus
{
    public class ChangeStatusTicketService : IChangeStatusTicketService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IMainContext _mainContext;
        public ChangeStatusTicketService(IMongoDbContext mongoContext,
            IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _mainContext = mainContext;
        }

        public GenericResultDto ChangeStatus(ChangeStatusTicketInputDto model)
        {
            var result = new GenericResultDto();

            var currnetTikcet = _mongoContext.Tickets.SingleOrDefault(t => t.Id == model.TicketId);

            if (currnetTikcet is null)
            {
                return result.OperationFailed("تیکت پیدا نشد");
            }

            var currentUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId &&
            u.IsActive &&
            !u.IsDeleted);

            if (currentUser is null)
            {
                return result.OperationFailed("کاربر یافت نشد");
            }

            var currentRole = _mainContext.UserInRoles.First(u => u.UserId == model.UserId);

            var role = _mainContext.Roles.SingleOrDefault(u => u.Id == currentRole.RoleId);

            if (role is null)
            {
                return result.OperationFailed("چنین نقشی وجود ندارد");
            }

            if (!role.IsAdmin)
            {
                return result.OperationFailed("فقط ادمین اجازه تغییر وضعیت تیکت را دارد");
            }

            currnetTikcet.UpdateBy = currentUser.Name;
            currnetTikcet.Status = model.Status;
            currnetTikcet.UpdatedAt = DateTime.UtcNow;
            currnetTikcet.UpdateById = currentUser.Id;

            _mongoContext.Tickets.Update(currnetTikcet);
            _mongoContext.SaveChanges();

            return result.OperationSuccessful("وضعیت جدید ثبت شد");
        }
    }

    public class ChangeStatusTicketInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string TicketId { get; set; }

        public TicketStatus Status { get; set; }
    }
}
