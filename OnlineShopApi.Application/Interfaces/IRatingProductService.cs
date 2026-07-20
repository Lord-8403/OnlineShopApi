using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CommentServices.Commands.AddComment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRatingProductService
    {
        public GenericResultDto Rating(RatingProductInputDto model);
    }
}
