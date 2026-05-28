using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Queries.ReadAll
{
    public class ReadCommentService : IReadCommentService
    {
        private readonly IMainContext _mainContext;
        private readonly IMongoDbContext _mongoContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;

        public ReadCommentService(IMongoDbContext mongoContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _mainContext = mainContext;
        }

        public GenericResultDto<List<ReadCommentDto>> AllComments(ReadCommentInputDto filter)
        {
            var queries = _mongoContext.Comments.AsQueryable();

            // فیلتر بر اساس UserId
            if (!string.IsNullOrWhiteSpace(filter.UserId))
            {
                queries = queries.Where(q => q.UserId == filter.UserId);
            }

            // فیلتر بر اساس متن کامنت
            if (!string.IsNullOrWhiteSpace(filter.Comment))
            {
                queries = queries.Where(q => q.CommentText != null && q.CommentText.Contains(filter.Comment));
            }

            // فیلتر از تاریخ
            var fromDateTime = filter.FromDateTime.ToGregorianDateTime();
            if (fromDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreationTime > fromDateTime.Model);
            }

            // فیلتر تا تاریخ
            var toDateTime = filter.ToDateTime.ToGregorianDateTime();
            if (toDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreationTime < toDateTime.Model);
            }

            // مرتب‌سازی بر اساس تاریخ (جدیدترین اول)
            queries = queries.OrderByDescending(p => p.CreationTime);

            var commentsList = queries.ToList();

            // تبدیل به DTO
            var comments = commentsList.Select(x => new ReadCommentDto
            {
                CommentId = x.Id,
                UserId = x.UserId,
                UserName = x.UserName,
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Comment = x.CommentText,
                Rate = x.Rate,
                Like = x.Like,
                DisLike = x.DisLike,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(x.CreationTime)
            }).ToList();

            return new GenericResultDto<List<ReadCommentDto>>
            {
                IsSuccess = true,
                Message = "تمام کامنت ها با موفقیت دریافت شدند",
                Model = comments
            };
        }
    }

    public class ReadCommentInputDto
    {
        public string? UserId { get; set; }
        public string? Comment { get; set; }
        public string? FromDateTime { get; set; }
        public string? ToDateTime { get; set; }
    }

    public class ReadCommentDto
    {
        public string CommentId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Comment { get; set; }
        public double Rate { get; set; }
        public int Like { get; set; }   
        public int DisLike { get; set; }
        public string CreationTime { get; set; }
    }
}