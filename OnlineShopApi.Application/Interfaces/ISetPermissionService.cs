using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface ISetPermissionService
    {
        public GenericResultDto Set(SetPermissionInputDto ids);
        public GenericResultDto Update(SetPermissionInputDto ids);
    }
}
