using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string? Name { get; set; }
        public string ParentId { get; set; }
        public string? AssetId { get; set; }
        public string Description { get; set; }
        public List<Product>? Products { get; set; }
        public Asset? Asset { get; set; }
    }
}
