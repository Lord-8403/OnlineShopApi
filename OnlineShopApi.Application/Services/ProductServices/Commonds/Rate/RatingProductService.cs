using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Rate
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

            if (string.IsNullOrEmpty(model.ProductId))
            {

                return result.OperationFailed("شناسه کالا معتبر نیست");
            }

            if (string.IsNullOrEmpty(model.UserId))
            {

                return result.OperationFailed("شناسه کاربر معتبر نیست");
            }

            var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == model.ProductId && !p.IsDeleted);

            if (existProduct is null)
            {
                return result.OperationFailed("کالای مورد نظر یافت نشد");
            }

            var existUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            if (existUser is null)
            {
                return result.OperationFailed("کاربر یافت نشد");
            }

            var duplicatePoints = _mainContext.Ratings.SingleOrDefault(dp => dp.UserId == model.UserId && dp.ProductId == model.ProductId);

            if (duplicatePoints is not null)
            {
                duplicatePoints.Value = model.Score;
                _mainContext.Ratings.Update(duplicatePoints);
                _mainContext.SaveChanges(); 

                var AllRates = _mainContext.Ratings.Where(r => r.ProductId == model.ProductId);
                var NewAverage = AllRates.Any() ? AllRates.Average(v => v.Value) : model.Score;

                existProduct.AverageRating = NewAverage;
                _mainContext.Products.Update(existProduct);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("امتیاز شما ثبت شد");
            }

            var newRating = new Rating
            {
                UserId = model.UserId,
                ProductId = model.ProductId,
                Value = model.Score
            };

            _mainContext.Ratings.Add(newRating);
            _mainContext.SaveChanges();

            var allRates = _mainContext.Ratings.Where(r => model.ProductId == r.ProductId);

            var newAverage = allRates.Any() ? allRates.Average(v => v.Value) : model.Score;

            existProduct.AverageRating = newAverage;

            _mainContext.Products.Update(existProduct);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("امتیاز شما ثبت شد");
        }
    }
    public class RatingProductInputDto
    {
        [RegularExpression(@"\S+", ErrorMessage = "شناسه کالا نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کالا حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? ProductId { get; set; }

        [RegularExpression(@"\S+", ErrorMessage = "شناسه کاربر نمی‌تواند خالی یا فقط شامل فاصله باشد")]
        [MaxLength(50, ErrorMessage = "شناسه کاربر حداکثر 50 کاراکتر می‌تواند باشد")]
        public string? UserId { get; set; }

        [Range(0, 5, ErrorMessage = "امتیاز باید از 1 تا 5 باشد")]
        public int Score { get; set; }
    }
}
