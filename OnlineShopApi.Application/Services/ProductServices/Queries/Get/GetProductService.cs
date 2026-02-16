using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Queries.Get
{
    public class GetProductService : IGetProductService

    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        public GetProductService(IMainContext mainContext, IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public GenericResultDto<GetProductDto> GetProduct(GetProductInputDto input)
        {
            var result = new GenericResultDto<GetProductDto>();

            var existProduct = _mainContext.Products.SingleOrDefault(p => p.Id == input.ProductId && !p.IsDeleted);

            if (existProduct is null)
            {
                return result.OperationFailed("کالا موجود نیست");
            }

            var productDto = new GetProductDto
            {
                Id = existProduct.Id,
                Name = existProduct.Name,
                IsPublished = existProduct.IsPublished,
                Price = existProduct.Price,
                Description = existProduct.Description,
                Entity = existProduct.Entity,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(existProduct.CreationTime),
                DeletionTime = _gregorianDateToPersian.ToPersianDateTime(existProduct.DeletionTime)
            };

            return result.OperationSuccessful(productDto);
        }
    }

    public class GetProductInputDto
    {
        public string ProductId { get; set; }
    }

    public class GetProductDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public bool IsPublished { get; set; }
        public int Price { get; set; }
        public string? Description { get; set; }
        public int Entity { get; set; }
        public string? CreationTime { get; set; }
        public string? DeletionTime { get; set; }
    }
}
