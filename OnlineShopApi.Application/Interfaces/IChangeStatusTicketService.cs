using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.TicketServices.Commands.ChangeStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IChangeStatusTicketService
    {
        public GenericResultDto ChangeStatus(ChangeStatusTicketInputDto model);
    }
}
