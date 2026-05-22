using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.ReplyComment
{
    public class ReplyCommentService : IReplyCommentService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IMainContext _mainContext;

        public ReplyCommentService(IMongoDbContext mongoContext, IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _mainContext = mainContext;
        }

        public GenericResultDto ReplyToComment(ReplyCommentInputDto model)
        {
            var result = new GenericResultDto();

            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if(existUser is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            // پیدا کردن کامنت اصلی
            var existingComment = _mongoContext.Comments
                .FirstOrDefault(c => c.Id == model.CommentId);

            if (existingComment is null)
            {
                return result.OperationFailed("دیدگاهی یافت نشد");
            }

            // بررسی وجود کاربر (اختیاری - می‌توانی از توکن بگیری)
            // ثبت پاسخ جدید (نظر با امتیاز 1 تا 5)
            if (model.Score >= 1 && model.Score <= 5)
            {
                var newReply = new CommentReply
                {
                    ReplyId = Guid.NewGuid().ToString(),
                    ParentCommentId = existingComment.Id,
                    UserId = model.UserId,
                    UserName = existUser.Name ?? "کاربر",
                    CommentText = model.Comment,
                    Like = 0,
                    DisLike = 0,
                    CreationTime = DateTime.Now,
                    UserLikes = new List<string>(),
                    UserDisLikes = new List<string>()
                };

                existingComment.Replies.Add(newReply);
                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("پاسخ شما با موفقیت ثبت شد");
            }

            // دیسلایک (Score == 6)
            if (model.Score == 6)
            {
                // چک کردن اینکه کاربر قبلاً دیسلایک نکرده باشد
                if (existingComment.UserDisLikes.Contains(model.UserId))
                {
                    existingComment.DisLike--;
                    return result.OperationFailed("Dislike removed!");
                }

                // اگر قبلاً لایک کرده بود، لایک را بردار
                if (existingComment.UserLikes.Contains(model.UserId))
                {
                    existingComment.UserLikes.Remove(model.UserId);
                    existingComment.Like--;
                }

                existingComment.UserDisLikes.Add(model.UserId);
                existingComment.DisLike++;
                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("دیسلایک شما ثبت شد");
            }

            // لایک (Score == 7)
            if (model.Score == 7)
            {
                // چک کردن اینکه کاربر قبلاً لایک نکرده باشد
                if (existingComment.UserLikes.Contains(model.UserId))
                {
                    //existingComment.
                    existingComment.Like--;
                    return result.OperationFailed("Like removed!");
                }

                // اگر قبلاً دیسلایک کرده بود، دیسلایک را بردار
                if (existingComment.UserDisLikes.Contains(model.UserId))
                {
                    existingComment.UserDisLikes.Remove(model.UserId);
                    existingComment.DisLike--;
                }

                existingComment.UserLikes.Add(model.UserId);
                existingComment.Like++;
                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("لایک شما ثبت شد");
            }

            return result.OperationFailed("عملیات نامعتبر");
        }
    }

    public class ReplyCommentInputDto
    {
        [Required(ErrorMessage = "شناسه کامنت الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string CommentId { get; set; }

        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }

        [MaxLength(1000, ErrorMessage = "نظر شما حداکثر 1000 کاراکتر می‌تواند باشد")]
        public string Comment { get; set; }

        [Range(1, 7, ErrorMessage = "امتیاز باید از 1 تا 7 باشد")]
        public int Score { get; set; }
    }
}