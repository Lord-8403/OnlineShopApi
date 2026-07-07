using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Enums
{
    public enum PayStatus
    {
        Start, // شروع ثبت سفارش
        InProcess, // در حال ثبت سفارش
        OrderPlaced, // سفارش ثبت شد
        Fail, // اختلال در روند ثبت سفارش
        AwaitingStoreApproval, // در انتظار تایید فروشگاه
        Preparing, // سفارش در حال اماده سازی
        ReadyForDelivery, //سفارش اماده تحویل
        CourierDelivery, // تحویل پیک داده شده
        Finish, //پایان روند سفارش و دریافت محصول توسط مشتری
    }
}
