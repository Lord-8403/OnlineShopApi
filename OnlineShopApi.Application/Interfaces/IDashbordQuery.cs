using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.Dashbord.Queries.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IDashbordQuery
    {
        public GenericResultDto<DashbordQueryOutputDto> Get();
    }
}
