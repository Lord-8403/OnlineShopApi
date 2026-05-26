using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Tickets : BaseMongoEntity
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string AssetId { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateById { get; set; }

        public Asset? Asset { get; set; }
        public List<TicketReply> Replies { get; set; }

        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public TicketCategory Category { get; set; }
    }
}
