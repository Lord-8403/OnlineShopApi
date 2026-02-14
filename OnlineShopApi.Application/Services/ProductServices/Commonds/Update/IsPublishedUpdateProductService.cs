using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Update
{
    public class IsPublishedUpdateProductService : IIsPublishedUpdateProductService
    {
        private readonly IMainContext _context;
        public IsPublishedUpdateProductService(IMainContext context)
        {
            _context = context;
        }

        public GenericResultDto UpdateIsPublished(IsPublishedUpdateProductInputDto input)
        {
            var operationResult = new GenericResultDto();

            var currentProduct = _context.Products.SingleOrDefault(w => w.Id == input.Id);
            if (currentProduct is null)
            {
                return operationResult.OperationFailed("Product not found!!");
            }

            currentProduct.IsPublished = input.IsPublished;

            _context.Products.Update(currentProduct);
            _context.SaveChanges();

            return operationResult.OperationSuccessful($"وضعیت کالا به {input.IsPublished} تغییر یافت");
        }
    }
}
