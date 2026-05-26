using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class TicketReply : BaseMongoEntity
    {
        public string TicketId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRoleId { get; set; }
        public string UserRoleName { get; set; }
        public string ResponseMessage { get; set; }
        public string AssetId { get; set; }
        public Asset? Asset { get; set; }
    }
}
