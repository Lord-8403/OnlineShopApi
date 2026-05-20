using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.ReplyComment
{
    public class ReplyCommentService : IReplyCommentService
    {
        private readonly IMainContext _mainContext;
        public ReplyCommentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto ReplyToComment(ReplyCommentInputDto model)
        {
            var result = new GenericResultDto();

            var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == model.ProductId && !p.IsDeleted);

            if (existProduct is null)
                return result.OperationFailed("کالای مورد نظر پیدا نشد");

            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if (existUser is null)
                return result.OperationFailed("کاربر پیدا نشد");

            var existingComment = _mainContext.Comments.SingleOrDefault(c => c.Id == model.CommentId);
            var existingReply = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == model.CommentId);

            if (existingComment is null && existingReply is null)
            {
                return result.OperationFailed("دیدگاهی یافت نشد");
            }

            if (model.Score >= 1 && model.Score <= 5)
            {
                var newReply = new CommentRatings
                {
                    UserId = model.UserId,
                    ParentCommentId = model.CommentId,
                    Comment = model.Comment
                };

                var newCommentInReply = new CommentInReply
                {
                    ParentCommentId = model.CommentId,
                    ReplyId = newReply.Id
                };

                _mainContext.CommentInReply.Add(newCommentInReply);
                _mainContext.CommentRatings.Add(newReply);
            }
            else if (model.Score == 6)
            {
                var currentComment = _mainContext.Comments.SingleOrDefault(cr => cr.Id == model.CommentId);
                var currentReply = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == model.CommentId);

                if (currentReply is null && currentComment is null)
                {
                    return result.OperationFailed("دیدگاه مورد نظر پیدا نشد");
                }

                string id = currentReply.Id;
                bool isReply = true;

                if (currentComment is not null)
                {
                    id = currentComment.Id;
                    isReply = false;
                }

                if (!isReply)
                {
                    currentComment.DisLike++;
                    _mainContext.Comments.Update(currentComment);
                }
                else
                {
                    currentReply.DisLike++;
                    _mainContext.CommentRatings.Update(currentReply);
                }
            }
            else if (model.Score == 7)
            {
                var currentComment = _mainContext.Comments.SingleOrDefault(cr => cr.Id == model.CommentId);
                var currentReply = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == model.CommentId);

                if (currentReply is null && currentComment is null)
                {
                    return result.OperationFailed("دیدگاه مورد نظر پیدا نشد");
                }

                bool isReply = true;

                if (currentComment is not null)
                {
                    isReply = false;
                }

                if (!isReply)
                {
                    currentComment.Like++;
                    _mainContext.Comments.Update(currentComment);
                }
                else
                {
                    currentReply.Like++;
                    _mainContext.CommentRatings.Update(currentReply);
                }
            }

            _mainContext.SaveChanges();

            return result.OperationSuccessful("پاسخ شما ثبت شد");
        }
    }

    public class ReplyCommentInputDto
    {
        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string CommentId { get; set; }

        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "شناسه الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [MaxLength(1000, ErrorMessage = "نظر شما حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string Comment { get; set; }

        [Range(1, 7, ErrorMessage = "امتیاز باید از 1 تا 7 باشد")]
        public int Score { get; set; }
    }
}
