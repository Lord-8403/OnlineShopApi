using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.DeleteComment
{
    public class DeleteCommentService
    {
        private readonly IMainContext _mainContext;
        public DeleteCommentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto DeleteComment(DeleteCommentInputDto id)
        {
            var result = new GenericResultDto();

            var currentComment = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == id.CommentId);

            if (currentComment is null)
            {
                return result.OperationFailed("کامنت پیدا نشد");
            }

            var replies = _mainContext.CommentRatings.Where(r => r.ParentCommentId.Contains(id.CommentId));

            foreach (var item in replies)
            {
                item.IsDeleted = true;
                _mainContext.CommentRatings.Update(item);
            }

            currentComment.IsDeleted = true;

            _mainContext.CommentRatings.Update(currentComment);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("کامنت حذف شد");
        }
    }

    public class DeleteCommentInputDto
    {
        public string CommentId { get; set; }
    }
}