using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.EditComment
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

            var existProduct = _mainContext.Products.SingleOrDefault(u => u.Id == model.ProductId && !u.IsDeleted);

            if (existProduct is null)
            {
                return result.OperationFailed("کالا پیدا نشد");
            }

            var currentComment = _mainContext.CommentRatings
                .SingleOrDefault(c => c.UserId == model.UserId && c.ProductId == model.ProductId && !c.IsDeleted);
        
            if (currentComment is null)
            {
                return result.OperationFailed("شما دیدگاهی درباره این کالا ندارید");
            }

            currentComment.Comment = model.Comment;
            currentComment.Rate = model.Score;
            currentComment.Updatetime = DateTime.Now;

            _mainContext.CommentRatings.Update(currentComment);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("تغییر انجام شد");
        }
    }

    public class EditCommentInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه کالا حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? ProductId { get; set; }

        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? UserId { get; set; }

        [Range(1, 5, ErrorMessage = "امتیاز باید از 1 تا 5 باشد")]
        public int Score { get; set; }

        [MaxLength(1000, ErrorMessage = "نظر شما حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string Comment { get; set; }
    }
}
