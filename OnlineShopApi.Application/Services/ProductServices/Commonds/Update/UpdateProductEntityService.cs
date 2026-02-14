using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Update
{
    public class UpdateProductEntityService : IUpdateProductEntityService
    {
        private readonly IMainContext _mainContext;
        public UpdateProductEntityService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto UpdateEntity(UpdateProductEntityInputDto input)
        {
            var operationResult = new GenericResultDto();

            if(input.Entity < 1)
            {
                return operationResult.OperationFailed("تعداد باید بیشتر از صفر باشد");
            }

            var product = _mainContext.Products.SingleOrDefault(p => p.Id == input.ProductId);

            if (product is null)
            {
                return operationResult.OperationFailed("کالا موجود نمی باشد");
            }

            if (product.IsDeleted)
            {
                return operationResult.OperationFailed("کالا حذف شده");
            }

            product.Entity = input.Entity;
            _mainContext.Products.Update(product);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("موجودی کالا تغییر کرد");
        }
    }
}
