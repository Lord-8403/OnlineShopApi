using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CommentServices.Queries.ReadAll
{
    public class ReadCommentService : IReadCommentService
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        public ReadCommentService(IMainContext mainContext, IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public GenericResultDto<List<ReadCommentDto>> AllComments(ReadCommentInputDto filter)
        {
            var result = new List<ReadCommentDto>();

            var queries = _mainContext.Comments.Include(q => q.User).Include(q => q.Product).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.UserId))
            {
                queries = queries.Where(q => filter.UserId!.Contains(q.UserId));
            }

            if (!string.IsNullOrWhiteSpace(filter.Comment))
            {
                queries = queries.Where(q => q.Comment!.Contains(filter.Comment));
            }

            var FromDateTime = filter.FromDateTime.ToGregorianDateTime();
            if (FromDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreationTime > FromDateTime.Model);
            }

            var ToDateTime = filter.ToDateTime.ToGregorianDateTime();
            if (ToDateTime.IsSuccess)
            {
                queries = queries.Where(v => v.CreationTime < ToDateTime.Model);
            }

            queries = queries.OrderByDescending(p => p.CreationTime);

            var comments = queries.Select(x => new ReadCommentDto
            {
                Comment = x.Comment,
                UserId = x.UserId,
                Rate = x.Rate,
                ProductId = x.ProductId,
                CommentId = x.Id,
                Like = x.Like,
                DisLike = x.DisLike,
                User = x.User != null ? x.User.Name : null,
                Product =x.Product != null ? x.Product.Name : null
            }).ToList();

            return new GenericResultDto<List<ReadCommentDto>>
            {
                IsSuccess = true,
                Message = "تمام کامنت ها دریافت شدند",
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
        public string UserId { get; set; }
        public string ProductId { get; set; }
        public string User { get; set; }
        public string Product { get; set; }
        public string CommentId { get; set; }
        public string Comment { get; set; }
        public double Rate { get; set; }
        public int Like { get; set; }
        public int DisLike { get; set; }
    }
}
