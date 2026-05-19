using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CommentServices.Commands.AddCommetn;
using OnlineShopApi.Application.Services.CommentServices.Commands.EditComment;
using OnlineShopApi.Application.Services.CommentServices.Commands.ReplyComment;
using OnlineShopApi.Application.Services.CommentServices.Queries.GetComments;
using OnlineShopApi.Application.Services.CommentServices.Queries.ReadAll;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly IRatingProductService _ratingProductService;
        private readonly IEditCommentService _editCommentService;
        private readonly IGetCommentsService _getCommentsService;
        private readonly IReplyCommentService _replyCommentService;
        private readonly IReadCommentService _readCommentService;
        public CommentController(IRatingProductService ratingProductService,
            IEditCommentService editCommentService,
            IGetCommentsService getCommentsService,
            IReplyCommentService replyCommentService,
            IReadCommentService readCommentService)
        {
            _ratingProductService = ratingProductService;
            _editCommentService = editCommentService;
            _getCommentsService = getCommentsService;
            _replyCommentService = replyCommentService;
            _readCommentService = readCommentService;
        }

        [HttpPost("RatingProduct")]
        public IActionResult Rating([FromBody] RatingProductInputDto model)
        {
            var result = _ratingProductService.Rating(model);
            return Ok(result);
        }

        [HttpPut("EditComment")]
        public IActionResult UpdateComment([FromBody] EditCommentInputDto input)
        {
            var result = _editCommentService.EditComment(input);
            return Ok(result);
        }

        [HttpGet("GetComments")]
        public IActionResult GetComments([FromQuery] GetCommentsInputDto model)
        {
            var result = _getCommentsService.GetComments(model);
            return Ok(result);
        }

        [HttpPost("Reply")]
        public IActionResult Reply([FromBody] ReplyCommentInputDto model)
        {
            var result = _replyCommentService.ReplyToComment(model);
            return Ok(result);
        }

        [HttpPost("AllComments")]
        public IActionResult AllComments(ReadCommentInputDto model)
        {
            var result = _readCommentService.AllComments(model);
            return Ok(result);
        }
    }
}
