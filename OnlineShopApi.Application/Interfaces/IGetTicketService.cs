using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.TicketServices.Queries.GetTicket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetTicketService
    {
        public GenericResultDto<GetTicketDto> GetTicket(GetTicketInputDto model);
    }
}
