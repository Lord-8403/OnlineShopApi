using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.HomePage.Commands.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IContentService
    {
        public GenericResultDto Content(ContentInputDto model);
    }
}
