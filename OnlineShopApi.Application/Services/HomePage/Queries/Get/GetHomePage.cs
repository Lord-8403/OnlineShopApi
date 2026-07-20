using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Enums;

namespace OnlineShopApi.Application.Services.HomePage.Queries.Get
{
    public class GetHomePage : IGetHomePage
    {
        private readonly IMainContext _mainContext;
        private readonly FileConfiguration _file;

        public GetHomePage(IMainContext mainContext,
            IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public GenericResultDto<GetHomePageDto> GetHome(int topProductPage = 1,
                                                        int discountedPage = 1,
                                                        int lastItemPage = 1,
                                                        int pageSize = 10)
        {
            var result = new GenericResultDto<GetHomePageDto>();

            try
            {
                // --- TopProduct ---
                var topProducts = _mainContext.OrderItems
                    .AsNoTracking()
                    .Include(oi => oi.Product).ThenInclude(p => p.Asset)
                    .Where(oi => !oi.IsDeleted
                              && oi.Product != null
                              && !oi.Product.IsDeleted
                              && oi.Product.IsPublished
                              && oi.Product.Entity > 0)
                    .GroupBy(oi => new
                    {
                        oi.ProductId,
                        oi.Product.Name,
                        oi.Product.Price,
                        oi.Product.Discount,
                        oi.Product.PADD,
                        AssetPath = oi.Product.Asset != null ? oi.Product.Asset.Path : null
                    })
                    .Select(g => new
                    {
                        g.Key.ProductId,
                        g.Key.Name,
                        g.Key.Price,
                        g.Key.Discount,
                        g.Key.PADD,
                        g.Key.AssetPath,
                        TotalSold = g.Sum(oi => oi.Quantity)
                    })
                    .OrderByDescending(x => x.TotalSold)
                    .Skip((topProductPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(x => new TopProduct
                    {
                        Id = x.ProductId,
                        Name = x.Name,
                        Price = x.Price,
                        Discount = x.Discount,
                        PADD = x.PADD,
                        Path = x.AssetPath != null ? _file.ToUri(x.AssetPath) : null
                    })
                    .ToList();

                // --- DiscountedItem ---
                var discountedItems = _mainContext.Products
                    .AsNoTracking()
                    .Include(p => p.Asset)
                    .Where(p => !p.IsDeleted && p.IsPublished && p.Entity > 0 && p.Discount > 0)
                    .OrderByDescending(p => p.Discount)
                    .Skip((discountedPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(p => new DiscountedItem
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Discount = p.Discount,
                        PADD = p.PADD,
                        Path = p.Asset != null ? _file.ToUri(p.Asset.Path) : null
                    })
                    .ToList();

                // --- LastItem ---
                var lastItems = _mainContext.Products
                    .AsNoTracking()
                    .Include(p => p.Asset)
                    .Where(p => !p.IsDeleted && p.IsPublished && p.Entity > 0)
                    .OrderByDescending(p => p.CreationTime)
                    .Skip((lastItemPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(p => new LastItem
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Discount = p.Discount,
                        PADD = p.PADD,
                        Path = p.Asset != null ? _file.ToUri(p.Asset.Path) : null
                    })
                    .ToList();

                // --- Poster ---
                var posters = _mainContext.Assets
                    .AsNoTracking()
                    .Where(a => !a.IsDeleted && a.Usage == AssetUsage.Poster)
                    .OrderByDescending(a => a.CreationTime)
                    .ToList()
                    .Select(a => new Poster
                    {
                        PosterId = a.Id,
                        Path = _file.ToUri(a.Path)
                    })
                    .ToList();

                var output = new GetHomePageDto
                {
                    TopProduct = topProducts,
                    DiscountedItem = discountedItems,
                    LastItem = lastItems,
                    Poster = posters
                };

                return result.OperationSuccessful(output, "صفحه اصلی با موفقیت دریافت شد");
            }
            catch (Exception ex)
            {
                return result.OperationFailed($"خطا در دریافت صفحه اصلی: {ex.Message}");
            }
        }
    }

    public class GetHomePageDto
    {
        public List<TopProduct> TopProduct { get; set; }
        public List<DiscountedItem> DiscountedItem { get; set; }
        public List<LastItem> LastItem { get; set; }
        public List<Poster> Poster { get; set; }
    }

    public class TopProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal PADD { get; set; }
        public Uri Path { get; set; }
    }

    public class DiscountedItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal PADD { get; set; }
        public Uri Path { get; set; }
    }

    public class LastItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal PADD { get; set; }
        public Uri Path { get; set; }
    }

    public class Poster
    {
        public string PosterId { get; set; }
        public Uri Path { get; set; }
    }
}