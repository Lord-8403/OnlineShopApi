using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.ProductServices.Queries.GetComments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetCommentsService
    {
        public GenericResultDto<List<GetCommentsDto>> GetComments(GetCommentsInputDto model);
    }
}
