using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Queries.GetComments
{
    public class GetCommentsService : IGetCommentsService
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        public GetCommentsService(IMainContext mainContext, IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public GenericResultDto<List<GetCommentsDto>> GetComments(GetCommentsInputDto model)
        {
            var result = new GenericResultDto<List<GetCommentsDto>>();

            var comments = _mainContext.Comments.Include(r => r.User).Where(c => c.ProductId == model.ProductId);
            var commentIds = comments.Select(c => c.Id).ToList(); 
            var replies = _mainContext.CommentInReply.Where(r => commentIds.Contains(r.ParentCommentId)).ToList();
            comments = comments.OrderByDescending(c => c.CreationTime);

            var ratings = _mainContext.CommentRatings.AsQueryable().ToList();

            var replyDto = replies.Select(i => new CommentInReplyDto
            {
                UserId = comments.Select(p => p.UserId).FirstOrDefault(),
                UserName = comments.Select(p => p.User.Name).FirstOrDefault(),
                ParentCommentId = i.ParentCommentId,
                ReplyId = i.ReplyId,
                CreateTime = _gregorianDateToPersian.ToPersianDateTime(i.CreationTime),
                Comment = ratings.Select(i => i.Comment).FirstOrDefault()
            }).ToList();

            var query = comments.Select(c => new GetCommentsDto
            {
                CommentId = c.Id,
                UserId = c.UserId,
                Comment = c.Comment,
                Rate = c.Rate,
                CreateTime = _gregorianDateToPersian.ToPersianDateTime(c.CreationTime),
                UpdateTime = _gregorianDateToPersian.ToPersianDateTime(c.Updatetime),
                UserName = c.User != null ? c.User.Name : null,
                Like = c.Like,
                DisLike = c.DisLike,
                Replies = replyDto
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
        public List<CommentInReplyDto> Replies { get; set; }
    }

    public class CommentInReplyDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string ParentCommentId { get; set; }
        public string ReplyId { get; set; }
        public string CreateTime { get; set; }  
        public string Comment { get; set; }
    }
}
