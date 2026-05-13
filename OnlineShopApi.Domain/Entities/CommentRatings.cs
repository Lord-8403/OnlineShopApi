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
    [Index(nameof(ProductId), nameof(Rating))]
    public class CommentRating : BaseEntity
    {
        public string ProductId { get; set; }
        public string UserId { get; set; }
        public double Rate { get; set; }
        public string? Comment { get; set; }
        public Product Product { get; set; }
        public User User { get; set; }
        public DateTime Updatetime { get; set; }
    }
}
