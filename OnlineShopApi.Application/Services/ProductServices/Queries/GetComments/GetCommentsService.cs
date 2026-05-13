using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Queries.GetComments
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

        public GetCommentsOutputDto GetComments(GetCommentsInputDto model)
        {
            var result = new GetCommentsOutputDto();

            var comments = _mainContext.CommentRatings.Where(c => c.ProductId == model.ProductId);

            if (model.IsDeleted)
            {
                comments = comments.Where(c => c.IsDeleted);
            }

            comments = comments.OrderByDescending(c => c.CreationTime);

            var query = comments.Select(c => new GetCommentsDto
            {
                UserId = c.UserId,
                Comment = c.Comment,
                Rate = c.Rate,
                DateTime = c.CreationTime,
                UserName = c.User.Name
            }).ToList();

            return new GetCommentsOutputDto
            {
                Queries = query
            };
        }
    }

    public class GetCommentsInputDto
    {
        public bool IsDeleted { get; set; }

        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }
    }

    public class GetCommentsOutputDto
    {
        public List<GetCommentsDto> Queries { get; set; }
    }

    public class GetCommentsDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
        public double Rate { get; set; }
        public DateTime DateTime { get; set; }
    }
}
