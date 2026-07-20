using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.CategoryServices.Commands.MoveTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IMoveToCategoryService
    {
        public GenericResultDto Move(MoveToCategoryInputDto model);
    }
}
