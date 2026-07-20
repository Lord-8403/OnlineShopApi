using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Queries.Get
{
    public class GetProductService : IGetProductService

    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        private readonly FileConfiguration _file;
        public GetProductService(IMainContext mainContext,
            IGregorianDateToPersian gregorianDateToPersian,
            IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
            _file = file.Value;
        }

        public GenericResultDto<GetProductDto> GetProduct(GetProductInputDto input)
        {
            var result = new GenericResultDto<GetProductDto>();

            if (string.IsNullOrEmpty(input.ProductId))
            {
                return result.OperationFailed("شناسه کالا نمیتواند خالی باشد");
            }

            var existProduct = _mainContext.Products.Include(p => p.Asset).SingleOrDefault(p => p.Id == input.ProductId && !p.IsDeleted);

            var catePro = _mainContext.Categories.SingleOrDefault(cp => cp.Id == existProduct.CategoryId);

            if (existProduct is null)
            {
                return result.OperationFailed("کالا موجود نیست");
            }

            if(catePro is null)
            {
                return result.OperationFailed("دسته بندی وجود ندارد لطفا دسته بندی جدید را تعیین کنید");
            }

            var cate = new Category
            {
                Name = catePro.Name,
                Id = existProduct.CategoryId
            };

            var productDto = new GetProductDto
            {
                Id = existProduct.Id,
                Name = existProduct.Name,
                IsPublished = existProduct.IsPublished,
                Price = existProduct.Price,
                Description = existProduct.Description,
                Entity = existProduct.Entity,
                PADD = existProduct.PADD,
                Category = cate,
                Rate = existProduct.AverageRating,
                Discount = existProduct.Discount,
                Path = existProduct.Asset != null ? _file.ToUri(existProduct.Asset.Path) : null,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(existProduct.CreationTime),
                DeletionTime = _gregorianDateToPersian.ToPersianDateTime(existProduct.DeletionTime),
                AssetId = existProduct.AssetId
            };

            return result.OperationSuccessful(productDto);
        }
    }

    public class GetProductInputDto
    {
        [Required(ErrorMessage = "شناسه محصول الزامی است")]
        [MaxLength(50, ErrorMessage = "شناسه محصول حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ProductId { get; set; }
    }

    public class GetProductDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public bool IsPublished { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public string? CreationTime { get; set; }
        public string? DeletionTime { get; set; }
        public decimal PADD { get; set; }
        public decimal Discount { get; set; }
        public Uri? Path { get; set; }
        public double? Rate { get; set; }
        public Category? Category { get; set; }
        public string AssetId { get; set; }
    }

    public class Category
    {
        public string Name { get; set; }
        public string Id { get; set; }
    }
}
