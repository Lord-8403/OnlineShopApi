using Microsoft.EntityFrameworkCore;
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

            var existingComment = _mainContext.CommentRatings.SingleOrDefault(c => c.Id == model.CommentId && !c.IsDeleted);

            if (existingComment is null)
            {
                return result.OperationFailed("دیدگاهی یافت نشد");
            }

            var newReply = new CommentRating
            {
                ProductId = model.ProductId,
                UserId = model.UserId,
                ParentCommentId = model.CommentId,
                Comment = model.Comment
            };

            _mainContext.CommentRatings.Add(newReply);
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
    }
}
