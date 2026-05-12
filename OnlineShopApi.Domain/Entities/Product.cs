using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string? Name { get; set; }
        public bool IsPublished { get; set; }

        [Precision(18, 4)]
        public decimal Price { get; set; }

        //PriceAfterDefineDiscount
        [Precision(18, 4)]
        public decimal PADD { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }

        [Precision(18, 4)]
        public decimal Discount { get; set; }
        public double? AverageRating  { get; set; }
        public string? AssetId { get; set; }
        public Asset Asset { get; set; }
        public Category? Category { get; set; }
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<CommentsHighRating> CommentsHighRatings { get; set; } = new List<CommentsHighRating>();
        public ICollection<CommentsLowRating> CommentsLowRatings { get; set; } = new List<CommentsLowRating>();
    }
}
