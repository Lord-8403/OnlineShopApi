using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Create;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Edit;
using OnlineShopApi.Application.Services.ProductServices.Commands.Create;
using OnlineShopApi.Application.Services.ProductServices.Commands.Update;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;
using OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Delete;
using OnlineShopApi.Application.Services.ProductServices.Commands.Rate;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Update;
using OnlineShopApi.Application.Services.ProductServices.Queries.Get;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.Security;
using OnlineShopApi.Application.Services.ProductServices.Commonds.EditComment;
using OnlineShopApi.Application.Services.ProductServices.Queries.GetComments;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ICreateProductService _createProductService;
        private readonly IReadProductService _readProductService;
        private readonly IDeleteProductService _deleteProductService;
        private readonly IIsPublishedUpdateProductService _isPublishedUpdateProductService;
        private readonly IUpdateProductService _updateProductService;
        private readonly ICategoryService _createCategoryService;
        private readonly IUpdateProductEntityService _updateProductEntityService;
        private readonly IGetProductService _getProductService;
        private readonly IReadCategoryService _readCategoryService;
        private readonly IEditCategoryService _editCategoryService;
        private readonly IDefineDiscountService _defineDiscountService;
        private readonly IRatingProductService _ratingProductService;
        private readonly IEditCommentService _editCommentService;
        private readonly IGetCommentsService _getCommentsService;
        public ProductController(ICreateProductService createProductService,
            IReadProductService readProductService,
            IDeleteProductService deleteProductService,
            IIsPublishedUpdateProductService isPublishedUpdateProductService,
            IUpdateProductService updateProductService,
            ICategoryService createCategoryService,
            IUpdateProductEntityService updateProductEntityService,
            IGetProductService getProductService,
            IReadCategoryService readCategoryService,
            IEditCategoryService editCategoryService,
            IDefineDiscountService defineDiscountService,
            IRatingProductService ratingProductService,
            IEditCommentService editCommentService,
            IGetCommentsService getCommentsService)
        {
            _createProductService = createProductService;
            _readProductService = readProductService;
            _deleteProductService = deleteProductService;
            _isPublishedUpdateProductService = isPublishedUpdateProductService;
            _updateProductService = updateProductService;
            _createCategoryService = createCategoryService;
            _updateProductEntityService = updateProductEntityService;
            _getProductService = getProductService;
            _readCategoryService = readCategoryService;
            _editCategoryService = editCategoryService;
            _defineDiscountService = defineDiscountService;
            _ratingProductService = ratingProductService;
            _editCommentService = editCommentService;
            _getCommentsService = getCommentsService;
        }

        [JwtAuthorize("CreateProduct")]
        [HttpPost("Create")]
        public IActionResult Create([FromBody] CreateProductInputDto model)
        {
            var result = _createProductService.CreateProduct(model);
            return Ok(result);
        }

        [JwtAuthorize("ReadProduct")]
        [HttpGet("ReadAll")]
        public IActionResult ReadAll([FromQuery] ReadProductInputDto model)
        {
            var users = _readProductService.ReadAll(model);
            return Ok(users);
        }

        [JwtAuthorize("DeleteProduct")]
        [HttpDelete("Delete")]
        public IActionResult Delete([FromQuery] DeleteProductInputDto ProductId)
        {
            var result = _deleteProductService.DeleteProduct(ProductId);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("UpdateIsPublished")]
        public IActionResult UpdateIsPublished([FromBody] IsPublishedUpdateProductInputDto input)
        {
            var result = _isPublishedUpdateProductService.UpdateIsPublished(input);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("Update")]
        public IActionResult Update([FromBody] UpdateProductInputDto model)
        {
            var result = _updateProductService.UpdateProduct(model);
            return Ok(result);
        }

        [JwtAuthorize("CreateCategory")]
        [HttpPost("CreateCategory")]
        public IActionResult CreateCategory([FromBody] CreateCategoryInputDto input)
        {
            var result = _createCategoryService.CreateCategory(input);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("UpdateEntity")]
        public IActionResult UpdateEntity([FromBody] UpdateProductEntityInputDto model)
        {
            var result = _updateProductEntityService.UpdateEntity(model);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult Get([FromQuery] GetProductInputDto id)
        {
            var result = _getProductService.GetProduct(id);
            return Ok(result);
        }

        [HttpGet("ReadCategories")]
        public IActionResult ReadCategories()
        {
            var result = _readCategoryService.RaedCategories();
            return Ok(result);
        }

        [JwtAuthorize("UpdateCategory")]
        [HttpPut("UpdateCategory")]
        public IActionResult UpdateCategory([FromBody] EditCategoryInputDto model)
        {
            var result = _editCategoryService.EditCategory(model);
            return Ok(result);
        }

        [JwtAuthorize("DefineDiscount")]
        [HttpPost("DefineDiscount")]
        public IActionResult DefineDiscount([FromBody] DefineDiscountInputDto model)
        {
            var result = _defineDiscountService.Define(model);
            return Ok(result);
        }

        [HttpPost("RatingProduct")]
        public IActionResult Rating([FromBody] RatingProductInputDto model)
        {
            var result = _ratingProductService.Rating(model);
            return Ok(result);
        }

        [HttpPut("EditComment")]
        public IActionResult UpdateComment([FromBody] EditCommentInputDto input)
        {
            var result = _editCommentService.EditComment(input);
            return Ok(result);
        }

        [HttpGet("GetComments")]
        public IActionResult GetComments([FromQuery] GetCommentsInputDto model)
        {
            var result = _getCommentsService.GetComments(model);
            return Ok(result);
        }
    }
}
