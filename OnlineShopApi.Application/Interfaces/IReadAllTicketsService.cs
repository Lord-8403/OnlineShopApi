using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.TicketServices.Queries.ReadAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadAllTicketsService
    {
        public GenericResultDto<List<ReadAllTicketsDto>> ReadAllTickets(ReadAllTicketsInputDto filter);
    }
}
