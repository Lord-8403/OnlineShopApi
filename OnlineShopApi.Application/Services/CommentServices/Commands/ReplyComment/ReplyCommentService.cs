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

            if (existUser is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            // ========== 1️⃣ ثبت پاسخ جدید (امتیاز 1 تا 5) ==========
            if (model.Score >= 1 && model.Score <= 5)
            {
                var existingComment = _mongoContext.Comments
                    .FirstOrDefault(c => c.Id == model.CommentId);

                if (existingComment is null)
                {
                    return result.OperationFailed("دیدگاهی یافت نشد");
                }

                var newReply = new CommentReply
                {
                    ReplyId = Guid.NewGuid().ToString(),
                    ParentCommentId = existingComment.Id,
                    UserId = model.UserId,
                    UserName = existUser.Name ?? "کاربر",
                    CommentText = model.Comment,
                    Like = 0,
                    DisLike = 0,
                    CreationTime = DateTime.UtcNow,
                    UserLikes = new List<string>(),
                    UserDisLikes = new List<string>()
                };

                existingComment.Replies.Add(newReply);
                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                return result.OperationSuccessful("پاسخ شما با موفقیت ثبت شد");
            }

            // ========== 2️⃣ پیدا کردن هدف (کامنت اصلی یا ریپلای) ==========
            // ابتدا فرض کن CommentId متعلق به کامنت اصلی است
            var targetComment = _mongoContext.Comments
                .FirstOrDefault(c => c.Id == model.CommentId);

            CommentReply targetReply = null;
            bool isReply = false;

            // اگر کامنت اصلی پیدا نشد، به دنبال ریپلای بگرد
            if (targetComment is null)
            {
                var allComments = _mongoContext.Comments.ToList();
                foreach (var comment in allComments)
                {
                    var reply = comment.Replies.FirstOrDefault(r => r.ReplyId == model.CommentId);
                    if (reply != null)
                    {
                        targetReply = reply;
                        targetComment = comment;
                        isReply = true;
                        break;
                    }
                }
            }

            if (targetComment is null)
            {
                return result.OperationFailed("دیدگاهی یافت نشد");
            }

            // ========== 3️⃣ دیسلایک (Score == 6) ==========
            if (model.Score == 6)
            {
                if (!isReply)  // کامنت اصلی
                {
                    if (targetComment.UserDisLikes.Contains(model.UserId))
                    {
                        targetComment.UserDisLikes.Remove(model.UserId);
                        targetComment.DisLike--;
                        _mongoContext.Comments.Update(targetComment);
                        _mongoContext.SaveChanges();
                        return result.OperationSuccessful("دیسلایک شما حذف شد");
                    }

                    if (targetComment.UserLikes.Contains(model.UserId))
                    {
                        targetComment.UserLikes.Remove(model.UserId);
                        targetComment.Like--;
                    }

                    targetComment.UserDisLikes.Add(model.UserId);
                    targetComment.DisLike++;
                    _mongoContext.Comments.Update(targetComment);
                    _mongoContext.SaveChanges();
                    return result.OperationSuccessful("دیسلایک شما ثبت شد");
                }
                else  // ریپلای
                {
                    if (targetReply.UserDisLikes.Contains(model.UserId))
                    {
                        targetReply.UserDisLikes.Remove(model.UserId);
                        targetReply.DisLike--;
                        _mongoContext.Comments.Update(targetComment);
                        _mongoContext.SaveChanges();
                        return result.OperationSuccessful("دیسلایک شما حذف شد");
                    }

                    if (targetReply.UserLikes.Contains(model.UserId))
                    {
                        targetReply.UserLikes.Remove(model.UserId);
                        targetReply.Like--;
                    }

                    targetReply.UserDisLikes.Add(model.UserId);
                    targetReply.DisLike++;
                    _mongoContext.Comments.Update(targetComment);
                    _mongoContext.SaveChanges();
                    return result.OperationSuccessful("دیسلایک شما ثبت شد");
                }
            }

            // ========== 4️⃣ لایک (Score == 7) ==========
            if (model.Score == 7)
            {
                if (!isReply)  // کامنت اصلی
                {
                    if (targetComment.UserLikes.Contains(model.UserId))
                    {
                        targetComment.UserLikes.Remove(model.UserId);
                        targetComment.Like--;
                        _mongoContext.Comments.Update(targetComment);
                        _mongoContext.SaveChanges();
                        return result.OperationSuccessful("لایک شما حذف شد");
                    }

                    if (targetComment.UserDisLikes.Contains(model.UserId))
                    {
                        targetComment.UserDisLikes.Remove(model.UserId);
                        targetComment.DisLike--;
                    }

                    targetComment.UserLikes.Add(model.UserId);
                    targetComment.Like++;
                    _mongoContext.Comments.Update(targetComment);
                    _mongoContext.SaveChanges();
                    return result.OperationSuccessful("لایک شما ثبت شد");
                }
                else  // ریپلای
                {
                    if (targetReply.UserLikes.Contains(model.UserId))
                    {
                        targetReply.UserLikes.Remove(model.UserId);
                        targetReply.Like--;
                        _mongoContext.Comments.Update(targetComment);
                        _mongoContext.SaveChanges();
                        return result.OperationSuccessful("لایک شما حذف شد");
                    }

                    if (targetReply.UserDisLikes.Contains(model.UserId))
                    {
                        targetReply.UserDisLikes.Remove(model.UserId);
                        targetReply.DisLike--;
                    }

                    targetReply.UserLikes.Add(model.UserId);
                    targetReply.Like++;
                    _mongoContext.Comments.Update(targetComment);
                    _mongoContext.SaveChanges();
                    return result.OperationSuccessful("لایک شما ثبت شد");
                }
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