using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Pagination;
using OnlineShopApi.Common.Upload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductService : IReadProductService
    {
        private readonly IMainContext _context;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly FileConfiguration _file;
        public ReadProductService(IMainContext context, IGregorianDateToPersian gregorianDateToPersian, IOptions<FileConfiguration> file)
        {
            _context = context;
            _gregorianDateToPersian = gregorianDateToPersian;
            _file = file.Value;
        }
        public ReadProductOutputDto ReadAll(ReadProductInputDto model)
        {
            var products = _context.Products.Include(p => p.Asset).Where(d => !d.IsDeleted).AsQueryable();

            var minPrice = products.Any() ? products.Min(p => p.Price) : 0;
            var maxPrice = products.Any() ? products.Max(p => p.Price) : 0;

            if (!string.IsNullOrWhiteSpace(model.SearchText))
            {
                products = products.Where(i => i.Name!.Contains(model.SearchText) || i.Description!.Contains(model.SearchText));
            }

            if (!string.IsNullOrWhiteSpace(model.Category))
            {
                products = products.Where(p => p.CategoryId.Contains(model.Category));
            }

            if (model.IsPublished)
            {
                products = products.Where(p => p.IsPublished);
            }
            else
            {
                products = products.Where(p => !p.IsPublished);
            }

            if (model.IsDeleted)
            {
                products = products.Where(p => p.IsDeleted);
            }
            else
            {
                products = products.Where(p => !p.IsDeleted);
            }

            if (model.FromPrice.HasValue)
            {
                products = products.Where(p => p.Price >= model.FromPrice);
            }

            if (model.ToPrice.HasValue)
            {
                products = products.Where(p => p.Price <= model.ToPrice);
            }

            var FromDateTime = model.FromDateTime.ToGregorianDateTime();
            if (FromDateTime.IsSuccess)
            {
                products = products.Where(v => v.CreationTime > FromDateTime.Model);
            }

            var ToDateTime = model.ToDateTime.ToGregorianDateTime();
            if (ToDateTime.IsSuccess)
            {
                products = products.Where(v => v.CreationTime < ToDateTime.Model);
            }

            products = products.OrderByDescending(p => p.CreationTime);

            products = products.ToPaged(model.PageNumber, model.PageSize, out int RowsCount, out int PageStartRow);

            var Result = products.Select(p => new ReadProductDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                IsPublished = p.IsPublished,
                Price = p.Price,
                Description = p.Description,
                AssetId = p.AssetId,
                Entity = p.Entity,
                Discount = p.Discount,
                PADD = p.PADD,
                Path = p.Asset != null ? _file.ToUri(p.Asset.Path) : null,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(p.CreationTime),
                CategoryId = p.Category.Id,
                CategoryName = p.Category.Name,
            }).ToList();

            var productCount = products.Count();

            return new ReadProductOutputDto
            {
                Products = Result,
                RowsCount = RowsCount,
                PageStartRow = PageStartRow,
                Filter = model,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                ProductCounts = productCount
            };
        }
    }
}
