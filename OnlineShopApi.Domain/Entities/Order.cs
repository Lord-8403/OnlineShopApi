using Microsoft.EntityFrameworkCore;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Order : BaseEntity
    {
        public string? UserId { get; set; }

        [Precision(18, 4)]
        public decimal TotalAmount { get; set; }
        public PayStatus Status { get; set; }
        public User User { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
