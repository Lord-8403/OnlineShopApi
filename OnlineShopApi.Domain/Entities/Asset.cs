using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class Asset : BaseEntity
    {
        public string Path { get; set; }
        public AssetType AssetType { get; set; }
        public AssetUsage Usage { get; set; }
        public string ContentType { get; set; }
    }
}
