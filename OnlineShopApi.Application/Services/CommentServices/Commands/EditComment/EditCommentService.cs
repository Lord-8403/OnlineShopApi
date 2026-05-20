using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.EditComment
{
    public class EditCommentService : IEditCommentService
    {
        private readonly IMainContext _mainContext;
        public EditCommentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto EditComment(EditCommentInputDto model)
        {
            var result = new GenericResultDto();

            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if (existUser is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            var currentComment = _mainContext.Comments.SingleOrDefault(c => c.Id == model.CommentId && c.UserId == model.UserId);

            if (currentComment is not null)
            {
                currentComment.Comment = model.Comment;
                currentComment.Rate = model.Score;
                currentComment.Updatetime = DateTime.Now;

                _mainContext.Comments.Update(currentComment);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("تغییر انجام شد");
            }

            var currentReply = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == model.CommentId && c.UserId == model.UserId);
            
            if (currentReply is not null)
            {
                currentReply.Comment = model.Comment;
                currentReply.UpdateTime = DateTime.Now;

                _mainContext.SaveChanges();

                return result.OperationSuccessful("تغییر انجام شد");
            }
            return result.OperationFailed("دیدگاه مورد نظر پیدا نشد");
        }
    }

    public class EditCommentInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? CommentId { get; set; }

        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? UserId { get; set; }

        [Range(1, 5, ErrorMessage = "امتیاز باید از 1 تا 5 باشد")]
        public int Score { get; set; }

        [MaxLength(1000, ErrorMessage = "نظر شما حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string Comment { get; set; }
    }
}
