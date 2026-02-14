using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Create;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Delete;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Update;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.Security;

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
        public ProductController(ICreateProductService createProductService,
            IReadProductService readProductService,
            IDeleteProductService deleteProductService,
            IIsPublishedUpdateProductService isPublishedUpdateProductService,
            IUpdateProductService updateProductService,
            ICategoryService createCategoryService,
            IUpdateProductEntityService updateProductEntityService)
        {
            _createProductService = createProductService;
            _readProductService = readProductService;
            _deleteProductService = deleteProductService;
            _isPublishedUpdateProductService = isPublishedUpdateProductService;
            _updateProductService = updateProductService;
            _createCategoryService = createCategoryService;
            _updateProductEntityService = updateProductEntityService;
        }

        [JwtAuthorize("CreateProduct")]
        [HttpPost("Create")]
        public IActionResult Create([FromForm] CreateProductInputDto model)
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
        public IActionResult Delete([FromBody] DeleteProductInputDto ProductId)
        {
            var result = _deleteProductService.DeleteProduct(ProductId);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("UpdateIsPublished")]
        public IActionResult UpdateIsPublished([FromForm] IsPublishedUpdateProductInputDto input)
        {
            var result = _isPublishedUpdateProductService.UpdateIsPublished(input);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("Update")]
        public IActionResult Update([FromForm] UpdateProductInputDto model)
        {
            var result = _updateProductService.UpdateProduct(model);
            return Ok(result);
        }

        [JwtAuthorize("CreateCategory")]
        [HttpPost("CreateCategory")]
        public IActionResult CreateCategory([FromForm] CreateCategoryInputDto input)
        {
            var result = _createCategoryService.CreateCategory(input);
            return Ok(result);
        }

        [JwtAuthorize("UpdateProduct")]
        [HttpPut("UpdateEntity")]
        public IActionResult UpdateEntity([FromForm] UpdateProductEntityInputDto model)
        {
            var result = _updateProductEntityService.UpdateEntity(model);
            return Ok(result);
        }
    }
}
