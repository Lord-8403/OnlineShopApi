using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Delete
{
    public class DeleteProductService : IDeleteProductService
    {
        private readonly IMainContext _mainContext;
        public DeleteProductService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto DeleteProduct(DeleteProductInputDto input)
        {
            var operationResult = new GenericResultDto();

            var currentProduct = _mainContext.Products.SingleOrDefault(s  => s.Id.Equals(input.Id));
            if (currentProduct is null)
            {
                return operationResult.OperationFailed("Product not found!!");
            }

            currentProduct.IsDeleted = true;
            currentProduct.DeletionTime = DateTime.Now;

            _mainContext.Products.Update(currentProduct);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("Delete successfully.");
        }
    }
}
