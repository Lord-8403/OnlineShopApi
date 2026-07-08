using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class SocialAddress : BaseEntity
    {
        public string Instagram { get; set; }
        public string Telegram { get; set; }
        public string Whatsapp { get; set; }
        public string Aparat { get; set; }
        public string Youtube { get; set; }
        public string LinkedIn { get; set; }
        public string Twitter { get; set; }
    }
}
