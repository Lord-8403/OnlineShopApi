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
        public GetCommentsOutputDto GetComments(GetCommentsInputDto model);
    }
}
