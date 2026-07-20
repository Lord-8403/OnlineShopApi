using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineShopApi.Common.Generators;

namespace OnlineShopApi.Domain.Entities
{
    public class BaseEntity
    {
        public string Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime DeletionTime { get; set; }
        public BaseEntity()
        {
            Id = GuidGenerator.GetNewGuId();
            CreationTime = DateTime.UtcNow;
            IsActive = true;
            IsDeleted = false;
        }
    }
}
