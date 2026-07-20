using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShopApi.Application.Services.Dashboard.Queries.Get
{
    public class DashboardQuery : IDashboardQuery
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly FileConfiguration _file;

        public DashboardQuery(IMainContext mainContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _file = file.Value; 
        }

        public GenericResultDto<DashboardQueryOutputDto> Get()
        {
            var result = new GenericResultDto<DashboardQueryOutputDto>();

            try
            {
                var now = DateTime.Now;
                var startOfDay = now.Date;
                var endOfDay = startOfDay.AddDays(1).AddTicks(-1); // پایان روز (23:59:59)
                var startOfWeek = now.AddDays(-(int)now.DayOfWeek).Date;
                var startOfMonth = new DateTime(now.Year, now.Month, 1);
                var startOfYear = new DateTime(now.Year, 1, 1);

                var orders = _mainContext.Orders
                    .Where(o => !o.IsDeleted)
                    .ToList();

                decimal totalSales = orders.Sum(o => o.TotalAmount);

                int totalOrders = orders.Count;

                int totalProducts = _mainContext.Products
                    .Count(p => !p.IsDeleted);

                int totalUsers = _mainContext.Users
                    .Count(u => !u.IsDeleted);

                int totalStock = _mainContext.Products
                    .Where(p => !p.IsDeleted)
                    .Sum(p => p.Entity);

                var topSellingProducts = _mainContext.OrderItems
                    .Include(oi => oi.Product)
                    .Where(oi => !oi.IsDeleted && oi.Product != null && !oi.Product.IsDeleted)
                    .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                    .Select(g => new TopProductDto
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.Name,
                        TotalSold = g.Sum(oi => oi.Quantity),
                        TotalRevenue = g.Sum(oi => oi.UnitPrice * oi.Quantity)
                    })
                    .OrderByDescending(p => p.TotalSold)
                    .Take(3)
                    .ToList();

                var topCustomers = _mainContext.Orders
                    .Include(o => o.User)
                    .Where(o => !o.IsDeleted && o.User != null && !o.User.IsDeleted)
                    .GroupBy(o => new { o.UserId, o.User.Name })
                    .Select(g => new TopCustomerDto
                    {
                        UserId = g.Key.UserId,
                        UserName = g.Key.Name,
                        TotalOrders = g.Count(),
                        TotalSpent = g.Sum(o => o.TotalAmount)
                    })
                    .OrderByDescending(c => c.TotalSpent)
                    .Take(3)
                    .ToList();

                var todaySales = orders
                    .Where(o => o.CreationTime >= startOfDay && o.CreationTime <= endOfDay)
                    .Sum(o => o.TotalAmount);

                var weekSales = orders
                    .Where(o => o.CreationTime >= startOfWeek)
                    .GroupBy(o => o.CreationTime.Date)
                    .Select(g => new ChartDataPointDto
                    {
                        Label = _gregorianDateToPersian.ToPersianDate(g.Key),
                        Value = g.Sum(o => o.TotalAmount)
                    })
                    .OrderBy(d => d.Label)
                    .ToList();

                var monthSales = orders
                    .Where(o => o.CreationTime >= startOfMonth)
                    .GroupBy(o => o.CreationTime.Date)
                    .Select(g => new ChartDataPointDto
                    {
                        Label = _gregorianDateToPersian.ToPersianDate(g.Key),
                        Value = g.Sum(o => o.TotalAmount)
                    })
                    .OrderBy(d => d.Label)
                    .ToList();

                var yearSales2 = orders
                    .Where(o => o.CreationTime >= startOfYear)
                    .GroupBy(o => o.CreationTime.Month)
                    .Select(g => new ChartDataPointDto
                    {
                        Label = GetMonthName(g.Key),
                        Value = g.Sum(o => o.TotalAmount)
                    })
                    .OrderBy(d => d.Label)
                    .ToList();

                var yearSales = orders
                 .GroupBy(o => new { o.CreationTime.Year, o.CreationTime.Month })
                 .Select(g => new ChartDataPointDto
                 {
                     Label = $"{g.Key.Year} - {GetMonthName(g.Key.Month)}",
                     Value = g.Sum(o => o.TotalAmount)
                 })
                 .OrderBy(d => d.Label)
                 .ToList();

                var allPosters = _mainContext.Assets.Where(p => p.Usage == AssetUsage.Poster);

                var posters = allPosters.Select(p => new Posters
                {
                    AssetId = p.Id,
                    AssetType = p.AssetType,
                    Path = _file.ToUri(p.Path)
                }).ToList();

                var output = new DashboardQueryOutputDto
                {
                    TotalSales = totalSales,
                    Orders = totalOrders,
                    TotalProducts = totalProducts,
                    TotalUsers = totalUsers,
                    TotalStock = totalStock,

                    TopSellingProducts = topSellingProducts,

                    TopCustomers = topCustomers,

                    TodaySales = todaySales,
                    WeekSalesChart = weekSales,
                    MonthSalesChart = monthSales,
                    YearSalesChart = yearSales,
                    TopProductsChart = topSellingProducts.Select(p => new ChartDataPointDto
                    {
                        Label = p.ProductName,
                        Value = p.TotalSold
                    }).ToList(),

                    Posters = posters
                };

                return result.OperationSuccessful(output, "داده‌های داشبورد با موفقیت دریافت شد");
            }
            catch (Exception ex)
            {
                return result.OperationFailed($"خطا در دریافت داده‌های داشبورد: {ex.Message}");
            }
        }

        private string GetMonthName(int month)
        {
            string[] months = { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
                               "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
            return months[month - 3];
        }
    }

    public class DashboardQueryOutputDto
    {
        public decimal TotalSales { get; set; }
        public int Orders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalStock { get; set; }

        public List<Posters> Posters { get; set; }

        public List<TopProductDto> TopSellingProducts { get; set; }

        public List<TopCustomerDto> TopCustomers { get; set; }

        public decimal TodaySales { get; set; }
        public List<ChartDataPointDto> WeekSalesChart { get; set; }
        public List<ChartDataPointDto> MonthSalesChart { get; set; }
        public List<ChartDataPointDto> YearSalesChart { get; set; }

        public List<ChartDataPointDto> TopProductsChart { get; set; }
    }

    public class TopProductDto
    {
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class TopCustomerDto
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class ChartDataPointDto
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
    }

    public class Posters
    {
        public string AssetId { get; set; }
        public Uri Path { get; set; }
        public AssetType AssetType { get; set; }
    }
}