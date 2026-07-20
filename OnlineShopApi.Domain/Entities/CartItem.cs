using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class CartItem : BaseEntity
    {
        public string? CartId { get; set; }
        public Cart? Cart { get; set; }
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public Uri? Path { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }
    }
}
