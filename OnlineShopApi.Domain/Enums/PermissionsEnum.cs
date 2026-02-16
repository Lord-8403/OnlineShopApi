using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Enums
{
    public enum PermissionsEnum
    {
        CreateUser = 0,
        UpdateRole = 1,
        DeleteRole = 2,
        ReadRole = 3,
        CreateCategory = 4,
        UpdateCategory = 5,
        ReadCategory = 6,
        ReadPermissions = 7,
        SetPermission = 8,
        ReadUserCart = 9,
        UpdateUser = 10,
        AddToCart = 11,
        Pay = 12,
        ReadCart = 13,
        ChangeQuantity = 14,
        RemoveItem = 15,
        DeleteUser = 16,
        ReadUser = 17,
        CreateProduct = 18,
        UpdateProduct = 19,
        DeleteProduct = 20,
        ReadProduct = 21,
        CreateRole = 22,
        GetUser = 23,
    }
}
