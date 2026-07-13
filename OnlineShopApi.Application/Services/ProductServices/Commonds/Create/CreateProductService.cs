using Microsoft.AspNetCore.Server.IISIntegration;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Commands.Create;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Create
{
    public class CreateProductService : ICreateProductService
    {
        private readonly IMainContext _mainContext;
        public CreateProductService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto CreateProduct(CreateProductInputDto input)
        {
            var operationResult = new GenericResultDto();

            var isNameExist = _mainContext.Products.SingleOrDefault(p => p.Name.Equals(input.Name) && !p.IsDeleted);
            var category = _mainContext.Categories.SingleOrDefault(c => c.Id == input.CategoryId && !c.IsDeleted);

            if (category is null)
            {
               return operationResult.OperationFailed("Category not found.");
            }

            if (isNameExist is not null)
            {
                return operationResult.OperationFailed("This name is already existed!!!!!!!!!!!!");
            }

            bool nullAssetId = string.IsNullOrWhiteSpace(input.AssetId);

            var newProduct = new Product
            {
                Name = input.Name,
                Price = input.Price,
                Description = input.Description,
                Entity = input.Entity,
                IsPublished = input.IsPublished,
                CategoryId = input.CategoryId,
                AssetId = nullAssetId ? null : input.AssetId,
                CategoryName = category.Name
            };

            _mainContext.Products.Add(newProduct);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("کالا به لیست محصولات اضافه شد");
        }
    }
}
