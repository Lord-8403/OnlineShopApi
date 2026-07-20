using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Role : BaseEntity
    {
        public string? RoleName { get; set; }
        public bool IsAdmin { get; set; }
    }
}
