using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Dashbord.Queries.Get
{
    public class DashbordQuery
    {
        private readonly IMainContext _mainContext;
        public DashbordQuery(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        //public GenericResultDto<DashbordQueryOutputDto> Get(DashbordQueryInputDto query)
        //{

        //}
    }

    public class DashbordQueryInputDto
    {

    }

    public class DashbordQueryOutputDto
    {

    }
}
