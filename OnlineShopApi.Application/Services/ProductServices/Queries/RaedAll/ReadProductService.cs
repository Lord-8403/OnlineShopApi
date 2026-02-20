using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Pagination;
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
        public ReadProductService(IMainContext context, IGregorianDateToPersian gregorianDateToPersian)
        {
            _context = context;
            _gregorianDateToPersian = gregorianDateToPersian;
        }
        public ReadProductOutputDto ReadAll(ReadProductInputDto model)
        {
            var products = _context.Products.Where(d => !d.IsDeleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchText))
            {
                products = products.Where(i => i.Name!.Contains(model.SearchText) || i.Description!.Contains(model.SearchText));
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

            var productList = products.ToList();

            products = products.OrderByDescending(p => p.CreationTime);

            products = products.ToPaged(model.PageNumber, model.PageSize, out int RowsCount, out int PageStartRow);

            var Result = productList.Select(p => new ReadProductDto
            {
                Id = p.Id,
                Name = p.Name,
                IsPublished = p.IsPublished,
                Price = p.Price,
                Description = p.Description,
                Entity = p.Entity,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(p.CreationTime),
                CategoryName = p.CategoryName
            }).ToList();

            return new ReadProductOutputDto
            {
                Products = Result,
                RowsCount = RowsCount,
                PageStartRow = PageStartRow,
                Filter = model
            };
        }
    }
}
