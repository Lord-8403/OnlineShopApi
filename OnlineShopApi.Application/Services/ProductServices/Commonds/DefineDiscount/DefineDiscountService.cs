using Microsoft.EntityFrameworkCore;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount
{
    public class DefineDiscountService : IDefineDiscountService
    {
        private readonly IMainContext _mainContext;
        public DefineDiscountService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Define(DefineDiscountInputDto model)
        {
            var result = new GenericResultDto();

            if (model.Discount > 100 || model.Discount < 0)
            {
                return result.OperationFailed("لطفا عددی بین 0 تا 100 را برای اعمال تخفیف وارد کنید");
            }

            var products = _mainContext.Products.Where(p => !p.IsDeleted && model.ProductId.Contains(p.Id)).AsQueryable();

            if (!products.Any())
            {
                return result.OperationFailed("چنین کالایی وجود ندارد");
            }

            try
            {
                decimal p = 0, s = 0;

                foreach (var item in products)
                {
                    p = (item.Price * model.Discount) / 100;

                    s = item.Price - p;

                    item.PADD = s;
                    item.Discount = model.Discount;
                    _mainContext.Products.Update(item);
                }

                //_mainContext.Products.UpdateRange(products);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("تخفیف با موفقیت اعمال شد");
            }
            catch (Exception ex)
            {
                return result.OperationFailed(ex.Message);
            }
        }
    }

    public class DefineDiscountInputDto
    {
        public List<string> ProductId { get; set; }
        public decimal Discount { get; set; } = 0;
    }
}
