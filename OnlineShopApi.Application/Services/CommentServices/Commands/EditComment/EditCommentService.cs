using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.EditComment
{
    public class EditCommentService : IEditCommentService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IMainContext _mainContext;
        public EditCommentService(IMongoDbContext mongoContext,
            IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _mainContext = mainContext;
        }

        public GenericResultDto EditComment(EditCommentInputDto model)
        {
            var result = new GenericResultDto();

            // پیدا کردن کامنت اصلی
            var existingComment = _mongoContext.Comments.SingleOrDefault(c => c.Id == model.CommentId &&
            c.UserId == model.UserId);

            if (existingComment is not null)
            {
                existingComment.CommentText = model.Comment;
                existingComment.Rate = model.Score;
                existingComment.Updatetime = DateTime.Now;

                var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == existingComment.ProductId
                 && !p.IsDeleted
                 && p.IsPublished);

                var AllRatings = _mongoContext.Comments
                .Where(c => c.ProductId == existProduct.Id)
                .Select(c => (double)c.Rate)
                .ToList();

                var NewAverage = AllRatings.Any() ? AllRatings.Average() : model.Score;

                existProduct.AverageRating = NewAverage;

                _mainContext.Products.Update(existProduct);
                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("تغییرات با موفقیت ذخیره شد");
            }
            
            // پیدا کردن Reply با استفاده از شناسه کامنت والد
            var parentComment = _mongoContext.Comments.FirstOrDefault(c => c.Replies.Any(r => r.ReplyId == model.CommentId && r.UserId == model.UserId));

            if (parentComment is not null)
            {
                var reply = parentComment.Replies.First(r => r.ReplyId == model.CommentId);
                reply.CommentText = model.Comment;

                _mongoContext.Comments.Update(parentComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("تغییرات با موفقیت ذخیره شد");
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