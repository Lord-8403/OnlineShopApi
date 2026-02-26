using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public string? Name { get; set; }
        public PermissionsEnum Enum { get; set; }
    }
}
