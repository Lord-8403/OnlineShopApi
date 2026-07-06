using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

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
                // --- پایه کوئری محصولات ---
                // فقط یه بار فیلتر پایه رو تعریف می‌کنیم
                // IsPublished = منتشر شده
                // Entity > 0  = موجود در انبار
                var baseQuery = _mainContext.Products
                    .AsNoTracking()
                    .Where(p => !p.IsDeleted && p.IsPublished && p.Entity > 0)
                    .Include(p => p.Asset);

                // --- TopProduct ---
                // معیار: پرفروش‌ترین + بیشترین امتیاز
                // ابتدا از OrderItems تعداد فروش هر محصول رو حساب می‌کنیم
                // بعد با AverageRating ترکیب می‌کنیم

                var soldCountMap = _mainContext.OrderItems
                    .AsNoTracking()
                    .Where(oi => !oi.IsDeleted)
                    .GroupBy(oi => oi.ProductId)
                    .Select(g => new { ProductId = g.Key, TotalSold = g.Sum(oi => oi.Quantity) })
                    .ToList();

                // محصولاتی که اصلاً فروخته نشدن هم باید باشن (TotalSold = 0)
                var topProducts = baseQuery
                    .ToList() // به خاطر join با soldCountMap که in-memory هست
                    .GroupJoin(
                        soldCountMap,
                        p => p.Id,
                        s => s.ProductId,
                        (p, sales) => new
                        {
                            Product = p,
                            TotalSold = sales.FirstOrDefault()?.TotalSold ?? 0
                        })
                    // ترکیب امتیاز فروش و ریتینگ برای رتبه‌بندی
                    .OrderByDescending(x => x.TotalSold)
                    .ThenByDescending(x => x.Product.AverageRating ?? 0)
                    .Skip((topProductPage - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new TopProduct
                    {
                        Id = x.Product.Id,
                        Name = x.Product.Name,
                        Price = x.Product.Price,
                        Discount = x.Product.Discount,
                        PADD = x.Product.PADD,
                        Path = x.Product.Asset != null ? _file.ToUri(x.Product.Asset.Path) : null
                    })
                    .ToList();

                // --- DiscountedItem ---
                // محصولاتی که Discount دارن، مرتب شده از بیشترین تخفیف
                var discountedItems = baseQuery
                    .Where(p => p.Discount > 0)
                    .OrderByDescending(p => p.Discount)
                    .Skip((discountedPage - 1) * pageSize)
                    .Take(pageSize)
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
                // جدیدترین محصولات بر اساس CreationTime
                var lastItems = baseQuery
                    .OrderByDescending(p => p.CreationTime)
                    .Skip((lastItemPage - 1) * pageSize)
                    .Take(pageSize)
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
                // از جدول Asset با Usage = Poster
                var posters = _mainContext.Assets
                    .AsNoTracking()
                    .Where(a => !a.IsDeleted && a.Usage == AssetUsage.Poster)
                    .OrderByDescending(a => a.CreationTime)
                    .Select(a => new Poster
                    {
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
        public Uri Path { get; set; }
    }
}