using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.PermissionServices.Commands.RemovePermission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IRemovePermissionService
    {
        public GenericResultDto Remove(RemovePermissionInputDto ids);
    }
}
