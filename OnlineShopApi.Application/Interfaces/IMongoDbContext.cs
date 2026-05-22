using Microsoft.EntityFrameworkCore;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IMongoDbContext
    {
        public DbSet<Comment> Comments { get; set; }
        public int SaveChanges();
    }
}
