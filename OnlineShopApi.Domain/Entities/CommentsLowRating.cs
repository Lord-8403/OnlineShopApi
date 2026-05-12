using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class CommentsLowRating : BaseEntity
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }
        public string Comment { get; set; }
        public double Rate
    }
}
