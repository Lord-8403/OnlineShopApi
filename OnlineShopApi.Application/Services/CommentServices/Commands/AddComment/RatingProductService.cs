using MongoDB.Bson;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.AddComment
{
    public class RatingProductService : IRatingProductService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IMainContext _mainContext;

        public RatingProductService(IMongoDbContext mongoContext, IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _mainContext = mainContext;
        }

        public GenericResultDto Rating(RatingProductInputDto model)
        {
            var result = new GenericResultDto();

            var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == model.ProductId && !p.IsDeleted);
            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if(existUser is null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            if(existProduct is null)
            {
                return result.OperationFailed("کالا پیدا نشد");
            }

            var existingComment = _mongoContext.Comments.SingleOrDefault(c => c.ProductId == model.ProductId && c.UserId == model.UserId);

            if (existingComment is not null)
            {
                // اگر قبلاً نظر داده بود، به جای درج جدید، آن را ویرایش کن
                existingComment.CommentText = model.Comment;
                existingComment.Rate = model.Score;
                existingComment.Updatetime = DateTime.Now;

                _mongoContext.Comments.Update(existingComment);
                _mongoContext.SaveChanges();

                var AllRatings = _mongoContext.Comments
                .Where(c => c.ProductId == model.ProductId)
                .Select(c => (double)c.Rate)
                .ToList();

                var NewAverage = AllRatings.Any() ? AllRatings.Average() : model.Score;

                existProduct.AverageRating = NewAverage;
                _mainContext.Products.Update(existProduct);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("امتیاز شما با موفقیت به‌روزرسانی شد");
            }

            // ثبت نظر جدید
            var newComment = new Comment
            {
                Id = ObjectId.GenerateNewId().ToString(),
                UserId = model.UserId,
                UserName = existUser.Name ?? "کاربر",
                ProductId = model.ProductId,
                ProductName = existProduct.Name ?? "کالای ناشناس",
                Rate = model.Score,
                CommentText = model.Comment,
                Like = 0,
                DisLike = 0,
                CreationTime = DateTime.Now,
                Updatetime = DateTime.Now,
                IsDeleted = false,
                UserLikes = new List<string>(),
                UserDisLikes = new List<string>(),
                Replies = new List<CommentReply>()
            };

            _mongoContext.Comments.Add(newComment);
            _mongoContext.SaveChanges();

            var allRatings = _mongoContext.Comments
                .Where(c => c.ProductId == model.ProductId)
                .Select(c => (double)c.Rate)
                .ToList();

            var newAverage = allRatings.Any() ? allRatings.Average() : model.Score;

            existProduct.AverageRating = newAverage;
            _mainContext.Products.Update(existProduct);
            _mainContext.SaveChanges();
            return result.OperationSuccessful("امتیاز شما با موفقیت ثبت شد");
        }
    }

    public class RatingProductInputDto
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