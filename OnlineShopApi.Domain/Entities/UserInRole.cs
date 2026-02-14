using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class UserInRole : BaseEntity
    {
        public string? UserId { get; set; }
        public string? RoleId { get; set; }
    }
}
