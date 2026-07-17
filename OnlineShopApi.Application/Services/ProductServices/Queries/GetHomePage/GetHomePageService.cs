using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Pagination;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Enums;

namespace OnlineShopApi.Application.Services.ProductServices.Queries.GetHomePage
{
    public class GetHomePageService : IGetHomePageService
    {
        private readonly IMainContext _mainContext;
        private readonly FileConfiguration _file;

        public GetHomePageService(IMainContext mainContext,
            IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public GenericResultDto<GetHomePageOutputDto> GetProducts(GetHomePageInputDto filter)
        {
            var products = _mainContext.Products
                .Include(p => p.Asset)
                .Include(p => p.Category)
                .Where(p => p.IsPublished && !p.IsDeleted)
                .AsQueryable();

            var minPrice = products.Any() ? products.Min(p => p.Price) : 0;
            var maxPrice = products.Any() ? products.Max(p => p.Price) : 0;

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
                products = products.Where(i => i.Name!.Contains(filter.SearchText) ||
                                               i.Description!.Contains(filter.SearchText));

            if (!string.IsNullOrWhiteSpace(filter.Category))
                products = products.Where(p => p.CategoryId.Contains(filter.Category));

            if (filter.FromPrice.HasValue)
                products = products.Where(p => p.Price >= filter.FromPrice);

            if (filter.ToPrice.HasValue)
                products = products.Where(p => p.Price <= filter.ToPrice);

            switch (filter.OrderFilter)
            {
                case OrderFilterEnum.TopScore:
                    products = products.OrderByDescending(p => p.AverageRating);
                    break;

                case OrderFilterEnum.LowScore:
                    products = products.OrderBy(p => p.AverageRating);
                    break;

                case OrderFilterEnum.HighPrice:
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case OrderFilterEnum.LowPrice:
                    products = products.OrderBy(p => p.Price);
                    break;

                case OrderFilterEnum.TopSell:
                    var soldData = _mainContext.OrderItems
                        .Where(oi => !oi.IsDeleted && oi.Product != null && !oi.Product.IsDeleted)
                        .GroupBy(oi => oi.ProductId)
                        .Select(g => new
                        {
                            ProductId = g.Key,
                            TotalSold = g.Sum(oi => oi.Quantity)
                        });

                    products = products
                        .Join(soldData,
                            p => p.Id,
                            s => s.ProductId,
                            (p, s) => new { Product = p, s.TotalSold })
                        .OrderByDescending(x => x.TotalSold)
                        .Select(x => x.Product);
                    break;

                case OrderFilterEnum.Discount:
                    products = products.OrderByDescending(p => p.Discount);
                    break;

                default:
                    products = products.OrderByDescending(p => p.CreationTime);
                    break;
            }

            products = products.ToPaged(filter.PageNumber, filter.PageSize, out int RowsCount, out int PageStartRow);

            var productList = products.ToList();

            var result = productList.Select(p => new GetHomePageDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Price = p.Price,
                Description = p.Description,
                AssetId = p.AssetId,
                Entity = p.Entity,
                Discount = p.Discount,
                PADD = p.PADD,
                Path = p.Asset != null ? _file.ToUri(p.Asset.Path) : null,
                CategoryId = p.Category?.Id,
                CategoryName = p.Category?.Name,
            }).ToList();

            return new GenericResultDto<GetHomePageOutputDto>
            {
                Model = new GetHomePageOutputDto
                {
                    Products = result,
                    Filter = filter,
                    RowsCount = RowsCount,
                    PageStartRow = PageStartRow,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    ProductCounts = RowsCount
                },
                IsSuccess = true,
                Message = "OK"
            };
        }
    }

    public class GetHomePageDto
    {
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public decimal Discount { get; set; }
        public decimal PADD { get; set; }
        public Uri? Path { get; set; }
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? AssetId { get; set; }
    }

    public class GetHomePageInputDto
    {
        public string? SearchText { get; set; }
        public OrderFilterEnum OrderFilter { get; set; }
        public int? FromPrice { get; set; }
        public int? ToPrice { get; set; }
        public string? Category { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GetHomePageOutputDto
    {
        public List<GetHomePageDto>? Products { get; set; }
        public GetHomePageInputDto? Filter { get; set; }
        public int RowsCount { get; set; }
        public int PageStartRow { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal MinPrice { get; set; }
        public int ProductCounts { get; set; }
    }
}