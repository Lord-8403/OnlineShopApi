using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.HomePage.Commands.DeletePoster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IDeletePosterService
    {
        public GenericResultDto DeletePoster(DeletePosterInputDto model);
    }
}
