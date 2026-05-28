using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.DeleteComment
{
    public class DeleteCommentService : IDeleteCommentService
    {
        private readonly IMongoDbContext _mongoContext;

        public DeleteCommentService(IMongoDbContext mongoContext)
        {
            _mongoContext = mongoContext;
        }

        public GenericResultDto DeleteComment(DeleteCommentInputDto model)
        {
            var result = new GenericResultDto();

            var existingComment = _mongoContext.Comments.SingleOrDefault(c => c.Id == model.CommentId);

            if (existingComment is not null)
            {
                _mongoContext.Comments.Remove(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("کامنت با موفقیت حذف شد");
            }

            var allComments = _mongoContext.Comments.ToList();

            foreach (var comment in allComments)
            {
                var reply = comment.Replies.FirstOrDefault(r => r.ReplyId == model.CommentId);

                if (reply is not null)
                {
                    comment.Replies.Remove(reply);
                    _mongoContext.Comments.Update(comment);
                    _mongoContext.SaveChanges();
                    return result.OperationSuccessful("پاسخ با موفقیت حذف شد");
                }
            }

            return result.OperationFailed("هیچ کامنتی پیدا نشد");
        }
    }

    public class DeleteCommentInputDto
    {
        [Required(ErrorMessage = "شناسه کامنت الزامی است")]
        public string CommentId { get; set; }
    }
}