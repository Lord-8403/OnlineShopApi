using OnlineShopApi.Application.Services.PermissionServices.Queries.ReadAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadPermissionService
    {
        public ReadPermissionOutputDto ReadAll(ReadPermissionInputDto model);
    }
}
