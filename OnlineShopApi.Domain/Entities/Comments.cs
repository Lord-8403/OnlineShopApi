using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Comments : BaseEntity
    {
        public string ProductId { get; set; }
        public string UserId { get; set; }
        public string Comment { get; set; }
        public double Rate { get; set; }
        public int Like { get; set; }
        public int DisLike { get; set; }
        public DateTime Updatetime { get; set; }
        public Product Product { get; set; }
        public User User { get; set; }
        public ICollection<Comments> Replies { get; set; } = new List<Comments>();
        public ICollection<CommentRatings> Ratings { get; set; } = new List<CommentRatings>();
        public ICollection<CommentInReply> CommentInReply { get; set; } = new List<CommentInReply>();
    }
}
