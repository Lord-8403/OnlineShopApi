using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.HomePage.Queries.GetContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IGetContentService
    {
        public GenericResultDto<GetcontentDto> GetContent();
    }
}
