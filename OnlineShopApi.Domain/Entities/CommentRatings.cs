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
    [Index(nameof(ProductId))]
    [Index(nameof(UserId))]
    [Index(nameof(ParentCommentId))]
    [Index(nameof(ProductId), nameof(Rate))]
    public class CommentRating : BaseEntity
    {
        public string ProductId { get; set; }
        public string UserId { get; set; }
        public string? ParentCommentId { get; set; }
        public double Rate { get; set; }
        public string? Comment { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
        public DateTime Updatetime { get; set; }

        [ForeignKey(nameof(ParentCommentId))]
        public virtual CommentRating? ParentComment { get; set; }
        public virtual ICollection<CommentRating> Replies { get; set; } = new List<CommentRating>();
    }
}
