using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopApi.Application.Services.CommentServices.Queries.GetComments
{
    public class GetCommentsService : IGetCommentsService
    {
        private readonly IMongoDbContext _mongoContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly IMainContext _mainContext;

        public GetCommentsService(IMongoDbContext mongoContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IMainContext mainContext)
        {
            _mongoContext = mongoContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _mainContext = mainContext;
        }

        public GenericResultDto<List<GetCommentsDto>> GetComments(GetCommentsInputDto model)
        {
            var result = new GenericResultDto<List<GetCommentsDto>>();

            // گرفتن همه کامنت‌های محصول (بدون Include، چون UserName داخل خود کامنت است)
            var comments = _mongoContext.Comments
                .Where(c => c.ProductId == model.ProductId.ToString())
                .OrderByDescending(c => c.CreationTime)
                .ToList();

            var currentUser = _mainContext.Users.SingleOrDefault(u => u.Id == model.UserId && !u.IsDeleted);

            // تبدیل به DTO
            var query = comments.Select(c => new GetCommentsDto
            {
                CommentId = c.Id,
                UserId = c.UserId,
                UserName = c.UserName,
                Comment = c.CommentText,
                Rate = c.Rate,
                Like = c.Like,
                DisLike = c.DisLike,
                IsLikedByCurrentUser = c.UserLikes.Contains(currentUser.Id),
                IsDislikedByCurrentUser = c.UserDisLikes.Contains(currentUser.Id),
                CreateTime = _gregorianDateToPersian.ToPersianDateTime(c.CreationTime),
                UpdateTime = _gregorianDateToPersian.ToPersianDateTime(c.Updatetime),
                Replies = c.Replies?.Select(r => new CommentInReplyDto
                {
                    ReplyId = r.ReplyId,
                    UserId = r.UserId,
                    UserName = r.UserName,
                    Comment = r.CommentText,
                    Like = r.Like,
                    DisLike = r.DisLike,
                    IsLikedByCurrentUser = r.UserLikes.Contains(currentUser.Id),
                    IsDislikedByCurrentUser = r.UserDisLikes.Contains(currentUser.Id),
                    CreateTime = _gregorianDateToPersian.ToPersianDateTime(r.CreationTime)
                }).ToList() ?? new List<CommentInReplyDto>()
            }).ToList();

            return new GenericResultDto<List<GetCommentsDto>>
            {
                IsSuccess = true,
                Message = "کامنت ها دریافت شدند",
                Model = query
            };
        }
    }

    public class GetCommentsInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string UserId { get; set; }
    }

    public class GetCommentsDto
    {
        public string CommentId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
        public double Rate { get; set; }
        public int Like { get; set; }
        public int DisLike { get; set; }
        public string CreateTime { get; set; }  
        public string UpdateTime { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public bool IsDislikedByCurrentUser { get; set; }
        public List<CommentInReplyDto> Replies { get; set; }
    }

    public class CommentInReplyDto
    {
        public string ReplyId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
        public int Like { get; set; }
        public int DisLike { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public bool IsDislikedByCurrentUser { get; set; }
        public string CreateTime { get; set; }
    }
}