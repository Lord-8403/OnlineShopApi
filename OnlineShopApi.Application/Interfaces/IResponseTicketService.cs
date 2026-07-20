using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.TicketServices.Commands.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IResponseTicketService
    {
        public GenericResultDto Response(ResponseTicketInputDto model);
    }
}
