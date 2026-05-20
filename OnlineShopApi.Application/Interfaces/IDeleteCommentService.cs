using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CommentServices.Commands.DeleteComment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IDeleteCommentService
    {
        public GenericResultDto DeleteComment(DeleteCommentInputDto id);
    }
}
