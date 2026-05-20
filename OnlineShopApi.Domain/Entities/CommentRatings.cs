using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class CommentRatings : BaseEntity
    {
        public string ParentCommentId { get; set; }
        public string UserId { get; set; }
        public int Like { get; set; }
        public int DisLike { get; set; }
        public DateTime UpdateTime { get; set; }
        public string Comment { get; set; }
        public Comments Comments { get; set; }
        public User User { get; set; }
    }
}
