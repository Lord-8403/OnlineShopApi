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
        public int Price { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        //public string? ImagePath { get; set; }
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public Category? Category { get; set; }
        //public List<CartItem>? CartItem { get; set; }
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
