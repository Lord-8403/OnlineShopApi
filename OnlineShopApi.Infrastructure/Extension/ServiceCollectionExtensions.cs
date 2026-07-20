using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.AssetServices.Commands.Upload;
using OnlineShopApi.Application.Services.AssetServices.Queries.Get;
using OnlineShopApi.Application.Services.AssetServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.Auth.ForgotPass;
using OnlineShopApi.Application.Services.Auth.GetRefreshTokenService;
using OnlineShopApi.Application.Services.Auth.Login;
using OnlineShopApi.Application.Services.Auth.LogoutService;
using OnlineShopApi.Application.Services.Auth.Me;
using OnlineShopApi.Application.Services.Auth.SignUp;
using OnlineShopApi.Application.Services.CartServices.Commands.AddToCart;
using OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity;
using OnlineShopApi.Application.Services.CartServices.Commands.Pay;
using OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart;
using OnlineShopApi.Application.Services.CartServices.Commands.UpdateOrderStatus;
using OnlineShopApi.Application.Services.CartServices.Queries.GetOrderItems;
using OnlineShopApi.Application.Services.CartServices.Queries.GetPayStatus;
using OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart;
using OnlineShopApi.Application.Services.CartServices.Queries.ReadAllOrders;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Create;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Delete;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Edit;
using OnlineShopApi.Application.Services.CategoryServices.Commands.MoveTo;
using OnlineShopApi.Application.Services.CategoryServices.Commands.SetSubset;
using OnlineShopApi.Application.Services.CategoryServices.Queries.GetChildren;
using OnlineShopApi.Application.Services.CategoryServices.Queries.GetParent;
using OnlineShopApi.Application.Services.CategoryServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.CategoryServices.Queries.ReadTree;
using OnlineShopApi.Application.Services.CommentServices.Commands.AddComment;
using OnlineShopApi.Application.Services.CommentServices.Commands.DeleteComment;
using OnlineShopApi.Application.Services.CommentServices.Commands.EditComment;
using OnlineShopApi.Application.Services.CommentServices.Commands.ReplyComment;
using OnlineShopApi.Application.Services.CommentServices.Queries.GetComments;
using OnlineShopApi.Application.Services.CommentServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.Dashboard.Queries.Get;
using OnlineShopApi.Application.Services.HomePage.Commands.Content;
using OnlineShopApi.Application.Services.HomePage.Commands.DeletePoster;
using OnlineShopApi.Application.Services.HomePage.Queries.Get;
using OnlineShopApi.Application.Services.HomePage.Queries.GetContent;
using OnlineShopApi.Application.Services.PermissionServices.Commands.RemovePermission;
using OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission;
using OnlineShopApi.Application.Services.PermissionServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;
using OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Delete;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Update;
using OnlineShopApi.Application.Services.ProductServices.Queries.Get;
using OnlineShopApi.Application.Services.ProductServices.Queries.GetHomePage;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Application.Services.RoleServices.Commonds.Create;
using OnlineShopApi.Application.Services.RoleServices.Queries.Roles;
using OnlineShopApi.Application.Services.Security.Cache;
using OnlineShopApi.Application.Services.TicketServices.Commands.ChangeStatus;
using OnlineShopApi.Application.Services.TicketServices.Commands.Open;
using OnlineShopApi.Application.Services.TicketServices.Commands.Response;
using OnlineShopApi.Application.Services.TicketServices.Commands.UserReply;
using OnlineShopApi.Application.Services.TicketServices.Queries.GetTicket;
using OnlineShopApi.Application.Services.TicketServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.UserServices.Commonds.Create;
using OnlineShopApi.Application.Services.UserServices.Commonds.Delete;
using OnlineShopApi.Application.Services.UserServices.Commonds.Update;
using OnlineShopApi.Application.Services.UserServices.Queries.Get;
using OnlineShopApi.Application.Services.UserServices.Queries.Read;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Security;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Persistence.Contexts;

namespace OnlineShopApi.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //AddScoped
            services.AddScoped<ICreateProductService, CreateProductService>();
            services.AddScoped<IReadProductService, ReadProductService>();
            services.AddScoped<ICreateUserService, CreateUserService>();
            services.AddScoped<IDeleteProductService, DeleteProductService>();
            services.AddScoped<IUpdateProductService, UpdateProductService>();
            services.AddScoped<IIsPublishedUpdateProductService, IsPublishedUpdateProductService>();
            services.AddScoped<IAddToCartService, AddToCartService>();
            services.AddScoped<IPayService, PayService>();
            services.AddScoped<ICategoryService, CreateCategoryService>();
            services.AddScoped<IDeleteUserService, DeleteUserService>();
            services.AddScoped<IUpdateUserService, UpdateUserService>();
            services.AddScoped<IUpdateProductEntityService, UpdateProductEntityService>();
            services.AddScoped<IReadUserCartService, ReadUserCartService>();
            services.AddScoped<ICreateRoleService, CreateRoleService>();
            services.AddScoped<IChangeQuantityService, ChangeQuantityService>();
            services.AddScoped<IRemoveFromCartService, RemoveFromCartService>();
            services.AddScoped<IReadUserService, ReadUserService>();
            services.AddScoped<ISetPermissionService, SetPermissionService>();
            services.AddScoped<IGetRefreshToken, GetRefreshToken>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ILogoutService, LogoutService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IReadPermissionService, ReadPermissionService>();
            services.AddScoped<IEditCategoryService, EditCategoryService>();
            services.AddScoped<IGetProductService, GetProductService>();
            services.AddScoped<IReadCategoryService, ReadCategoryService>();
            services.AddScoped<IGetUserService, GetUserService>();
            services.AddScoped<IRemovePermissionService, RemovePermissionService>();
            services.AddScoped<IReadRolesService, ReadRolesService>();
            services.AddScoped<IDashboardQuery, DashboardQuery>();
            services.AddScoped<IUploadAsset, UploadAsset>();
            services.AddScoped<IGetAssetService, GetAssetService>();
            services.AddScoped<IGetUserOrdersService, GetUserOrdersService>();
            services.AddScoped<IGetOrderItemsService, GetOrderItemsService>();
            services.AddScoped<IDefineDiscountService, DefineDiscountService>();
            services.AddScoped<IRatingProductService, RatingProductService>();
            services.AddScoped<IEditCommentService, EditCommentService>();
            services.AddScoped<IGetCommentsService, GetCommentsService>();
            services.AddScoped<IReplyCommentService, ReplyCommentService>();
            services.AddScoped<IReadCommentService, ReadCommentService>();
            services.AddScoped<IDeleteCommentService, DeleteCommentService>();
            services.AddScoped<IReadAllTicketsService, ReadAllTicketsService>();
            services.AddScoped<IGetTicketService, GetTicketService>();
            services.AddScoped<IResponseTicketService, ResponseTicketService>();
            services.AddScoped<IOpenTicketService, OpenTicketService>();
            services.AddScoped<IChangeStatusTicketService, ChangeStatusTicketService>();
            services.AddScoped<IUserReplyService, UserReplyService>();
            services.AddScoped<ISetSubsetCategoryService, SetSubsetCategoryService>();
            services.AddScoped<IReadTreeCategoryService, ReadTreeCategoryService>();
            services.AddScoped<IMoveToCategoryService, MoveToCategoryService>();
            services.AddScoped<IGetParentCategoryService, GetParentCategoryService>();
            services.AddScoped<IGetChildrenCategoryService, GetChildrenCategoryService>();
            services.AddScoped<IDeleteCategoryService, DeleteCategoryService>();
            services.AddScoped<IForgotPassService, ForgotPassService>();
            services.AddScoped<IGetHomePageService, GetHomePageService>();
            services.AddScoped<IReadAllAssetsService, ReadAllAssetsService>();
            services.AddScoped<IGetHomePage, GetHomePage>();
            services.AddScoped<IDeletePosterService, DeletePosterService>();
            services.AddScoped<IUpdateOrderStatusService, UpdateOrderStatusService>();
            services.AddScoped<IReadAllOrdersService, ReadAllOrdersService>();
            services.AddScoped<IContentService, ContentService>();
            services.AddScoped<IMe, Me>();
            services.AddScoped<IGetContentService, GetContentService>();
            services.AddScoped<ISignUpService, SignUpService>();
            services.AddScoped<IMongoDbContext, MongoDbContext>();
            services.AddScoped<IMainContext, MainContext>();

            //AddSingleton
            services.AddSingleton<IGregorianDateToPersian, GregorianDateToPersian>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IPolicyCache, PolicyCache>();
            services.AddSingleton<IUploadFile, UploadFile>();

            //Other

            return services;
        }
    }
}
