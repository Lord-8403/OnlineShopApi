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
    public class MainContext : DbContext, IMainContext
    {
        public MainContext(DbContextOptions<MainContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserInRole> UserInRoles { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RoleInPermission> RoleInPermissions { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<CommentRatings> CommentRatings { get; set; }
        public DbSet<Comments> Comments { get; set; }
        public DbSet<CommentInReply> CommentInReply { get; set; }
    }
}
