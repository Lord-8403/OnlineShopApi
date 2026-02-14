using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public enum PermissionEnum
    {
        //user
        CreateUser = 1,
        EditUser = 2,
        DeleteUser = 3,
        UpdateUser = 2,
        ReadUser = 4,
        //product
        CreateProduct = 5,
        UpdateProduct = 6,
        DeleteProduct = 7,
        ReadProduct = 8,
        //role
        CreateRole = 9,
        UpdateRole = 10,
        DeleteRole = 11,
        ReadRole = 12,
        //category
        CreateCategory = 13,
        UpdateCategory = 14,
        DeleteCategory = 15,
        ReadCategory = 16,
        //permission
        ReadPermissions = 17,
        SetPermission = 18,
        //cart
        ReadUserCart = 19,
        AddToCart = 20,
        Pay = 21,
        ReadCart = 22,
        ChangeQuantity = 23,
        RemoveItem = 24
    }
}
