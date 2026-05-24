using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Enums
{
    public enum TicketCategory
    {
        Account = 1,      // مشکل در حساب کاربری
        Payment = 2,      // مشکل در پرداخت
        Product = 3,      // مشکل در محصول
        Order = 4,        // مشکل در سفارش
        NotActive = 5,    //بن شدن کاربر
        Suggestion = 6,   //پیشنهاد
        Other = 7
    }
}
