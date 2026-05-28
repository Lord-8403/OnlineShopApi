using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CommentServices.Queries.ReadAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadCommentService
    {
        public GenericResultDto<List<ReadCommentDto>> AllComments(ReadCommentInputDto filter);
    }
}
