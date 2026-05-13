using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Commonds.EditComment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IEditCommentService
    {
        public GenericResultDto EditComment(EditCommentInputDto model);
    }
}
