using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.TicketServices.Commands.ChangeStatus;
using OnlineShopApi.Application.Services.TicketServices.Commands.Open;
using OnlineShopApi.Application.Services.TicketServices.Commands.Response;
using OnlineShopApi.Application.Services.TicketServices.Commands.UserReply;
using OnlineShopApi.Application.Services.TicketServices.Queries.GetTicket;
using OnlineShopApi.Application.Services.TicketServices.Queries.ReadAll;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly IResponseTicketService _responseTicketService;
        private readonly IReadAllTicketsService _readAllTicketsService;
        private readonly IGetTicketService _getTicketService;
        private readonly IOpenTicketService _openTicketService;
        private readonly IChangeStatusTicketService _changeStatusTicketService;
        private readonly IUserReplyService _userReplyService;
        public TicketController(IResponseTicketService responseTicketService,
            IReadAllTicketsService readAllTicketsService,
            IGetTicketService getTicketService,
            IOpenTicketService openTicketService,
            IChangeStatusTicketService changeStatusTicketService,
            IUserReplyService userReplyService)
        {
            _responseTicketService = responseTicketService;
            _readAllTicketsService = readAllTicketsService;
            _getTicketService = getTicketService;
            _openTicketService = openTicketService;
            _changeStatusTicketService = changeStatusTicketService;
            _userReplyService = userReplyService;
        }

        [HttpPost("OpenTicket")]
        public IActionResult Open([FromBody] OpenTicketInputDto model)
        {
            var result = _openTicketService.Open(model);
            return Ok(result);
        }

        [JwtAuthorize("ResponseTicket")]
        [HttpPost("ResponseTicket")]
        public IActionResult ResponseTicket([FromBody] ResponseTicketInputDto model)
        {   
            var result = _responseTicketService.Response(model);
            return Ok(result);
        }

        [JwtAuthorize("ChangeStatusTicket")]
        [HttpPost("ChangeStatusTicket")]
        public IActionResult ResponseTicket([FromBody] ChangeStatusTicketInputDto model)
        {   
            var result = _changeStatusTicketService.ChangeStatus(model);
            return Ok(result);
        }

        [JwtAuthorize("ReadAllTickets")]
        [HttpGet("ReadAllTickets")]
        public IActionResult ReadAllTickets([FromQuery] ReadAllTicketsInputDto model)
        {
            var result = _readAllTicketsService.ReadAllTickets(model);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetTicket([FromQuery] GetTicketInputDto model)
        {
            var result = _getTicketService.GetTicket(model);
            return Ok(result);
        }

        [HttpPost("UserReply")]
        public IActionResult UserReply(UserReplyInputDto model)
        {
            var result = _userReplyService.UserReply(model);
            return Ok(result);
        }
    }
}
