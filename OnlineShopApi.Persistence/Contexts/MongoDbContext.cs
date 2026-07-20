using Microsoft.EntityFrameworkCore;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Persistence.Contexts
{
    public class MongoDbContext : DbContext, IMongoDbContext
    {
        public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
        {

        }

        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tickets> Tickets { get; set; }
        public DbSet<TicketReply> TicketReply { get; set; }
    }
}
