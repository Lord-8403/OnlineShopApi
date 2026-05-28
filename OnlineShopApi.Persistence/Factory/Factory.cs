using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace OnlineShopApi.Persistence.Contexts
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MainContext>
    {
        public MainContext CreateDbContext(string[] args)
        {
            //var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "OnlineShopApi.Presentation");

            var basePath = Directory.GetCurrentDirectory();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Arsam.json")  // ✅ نام فایل سفارشی تو
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<MainContext>();
            var connectionString = configuration.GetConnectionString("MainConnectionString");

            optionsBuilder.UseSqlServer(connectionString);

            return new MainContext(optionsBuilder.Options);
        }
    }
}