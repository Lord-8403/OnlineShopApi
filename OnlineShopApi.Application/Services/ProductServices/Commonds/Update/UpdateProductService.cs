using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Update
{
    public class UpdateProductService : IUpdateProductService
    {
        private readonly IMainContext _mainContext;
        public UpdateProductService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto UpdateProduct(UpdateProductInputDto input)
        {
            var operationResult = new GenericResultDto();

            var currentProduct = _mainContext.Products.SingleOrDefault(s => s.Id.Equals(input.ProductId));
            
            if(currentProduct is null)
            {
                return operationResult.OperationFailed("چنین کالایی وجود ندارد!");
            }

            var duplicateName = _mainContext.Products.SingleOrDefault(p => p.Id != input.ProductId && p.Name.Equals(input.ProductName));
            
            if (duplicateName is not null)
            {
                return operationResult.OperationFailed("نام کالا تکراری است!");
            }

            currentProduct.Name = input.ProductName;
            currentProduct.Description = input.Description;
            currentProduct.Price = input.Price;
            currentProduct.IsPublished = input.IsPublished;
            currentProduct.Entity = input.Entity;
            currentProduct.AssetId = input.AssetId;
            currentProduct.CategoryId = input.CategoryId;
            currentProduct.Discount = input.Discount;

            _mainContext.Products.Update(currentProduct);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("کالا با موفقیت تغییر یافت.");
        }
    }
}
