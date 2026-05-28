using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.TicketServices.Commands.UserReply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IUserReplyService
    {
        public GenericResultDto UserReply(UserReplyInputDto model);
    }
}
