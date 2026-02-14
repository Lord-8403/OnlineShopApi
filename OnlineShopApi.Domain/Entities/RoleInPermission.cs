using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class RoleInPermission : BaseEntity
    {
        public string? RoleId { get; set; }
        public string? PermissionId { get; set; }
    }
}
