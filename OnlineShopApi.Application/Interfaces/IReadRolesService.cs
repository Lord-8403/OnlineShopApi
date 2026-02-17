using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.RoleServices.Queries.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IReadRolesService
    {
        public GenericResultDto<List<ReadRolesDto>> ReadRoles();
    }
}
