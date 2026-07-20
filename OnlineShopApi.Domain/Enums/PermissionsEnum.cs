using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Enums
{
    public enum PermissionsEnum
    {
        CreateUser = 1,
        UpdateUser = 2,
        DeleteUser = 3,
        ReadUser = 4,
        CreateProduct = 5,
        UpdateProduct = 6,
        DeleteProduct = 7,
        ReadProduct = 8,
        CreateRole = 9,
        UpdateRole = 10,
        DeleteRole = 11,
        ReadRole = 12,
        CreateCategory = 13,
        UpdateCategory = 14,
        ReadCategories = 16,
        ReadPermissions = 17,
        SetPermission = 18,
        ReadUserCart = 19,
        AddToCart = 20,
        Pay = 21,
        ReadCart = 22,
        ChangeQuantity = 23,
        RemoveItem = 24,
        GetUser = 25,
        RemovePermission = 26,
        GetDashboard = 27,
        DefineDiscount = 28,
        RatingProduct = 29,
        EditComment = 30,
        GetComments = 31,
        Reply = 32,
        AllComments = 33,
        DeleteComment = 34,
        ResponseTicket = 35,
        ReadAllTickets = 36,
        ChangeStatusTicket = 37,
        SetSubsetCategory = 38,
        Displacement = 39,
        GetParents = 40,
        GetChildren = 41,
        DeleteCategory = 42,
        ReadAllAssets = 43,
        DeletePoster = 44,
        UpdateOrderStatus = 45,
        ReadAllOrders = 46,
        SetContent = 47,
        Me = 48
    }
}
