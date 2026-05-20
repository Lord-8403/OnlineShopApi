using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.DeleteComment
{
    public class DeleteCommentService : IDeleteCommentService
    {
        private readonly IMainContext _mainContext;
        public DeleteCommentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto DeleteComment(DeleteCommentInputDto id)
        {
            var result = new GenericResultDto();

            var currentComment = _mainContext.Comments.SingleOrDefault(c => c.Id == id.CommentId);

            var currentReply = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == id.CommentId);

            if (currentComment is null && currentReply is null)
            {
                return result.OperationFailed("کامنت پیدا نشد");
            }

            var replies = _mainContext.CommentInReply.Where(r => r.ParentCommentId.Contains(id.CommentId) || r.ReplyId.Contains(id.CommentId));

            foreach (var item in replies)
            {
                _mainContext.CommentInReply.Remove(item);
            }

            _mainContext.Comments.Remove(currentComment);
            _mainContext.CommentRatings.Remove(currentReply);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("کامنت حذف شد");
        }
    }

    public class DeleteCommentInputDto
    {
        public string CommentId { get; set; }
    }
}