using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Commands.AddCommetn
{
    public class RatingProductService : IRatingProductService
    {
        private readonly IMainContext _mainContext;
        public RatingProductService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Rating(RatingProductInputDto model)
        {
            var result = new GenericResultDto();

            var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == model.ProductId && !p.IsDeleted);
            
            if (existProduct is null)
                return result.OperationFailed("کالای مورد نظر پیدا نشد");

            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);
            
            if (existUser is null)
                return result.OperationFailed("کاربر پیدا نشد");

            var existingComment = _mainContext.CommentRatings.SingleOrDefault(c => c.UserId == model.UserId && c.ProductId == model.ProductId && !c.IsDeleted);

            if (existingComment is not null)
            {
                return result.OperationFailed("شما قبلا درباره این محصول دیدگاه ثبت کردید");
            }
            else
            {
                var newComment = new CommentRating
                {
                    UserId = model.UserId,
                    ProductId = model.ProductId,
                    Rate = model.Score,
                    Comment = model.Comment
                };
                _mainContext.CommentRatings.Add(newComment);
            }

            _mainContext.SaveChanges();

            var allRatings = _mainContext.CommentRatings
                .Where(c => c.ProductId == model.ProductId && !c.IsDeleted)
                .Select(c => (double)c.Rate)
                .ToList();

            var newAverage = allRatings.Any() ? allRatings.Average() : model.Score;

            existProduct.AverageRating = newAverage;
            _mainContext.Products.Update(existProduct);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("امتیاز شما ثبت شد");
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