using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Commands.Create;
using OnlineShopApi.Application.Services.ProductServices.Commands.Update;
using OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Delete;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Update;
using OnlineShopApi.Application.Services.ProductServices.Queries.Get;
using OnlineShopApi.Application.Services.ProductServices.Queries.GetHomePage;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;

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
        private readonly IUpdateProductEntityService _updateProductEntityService;
        private readonly IGetProductService _getProductService;
        private readonly IDefineDiscountService _defineDiscountService;
        private readonly IGetHomePageService _getHomePageService;
        public ProductController(ICreateProductService createProductService,
            IReadProductService readProductService,
            IDeleteProductService deleteProductService,
            IIsPublishedUpdateProductService isPublishedUpdateProductService,
            IUpdateProductService updateProductService,
            IUpdateProductEntityService updateProductEntityService,
            IGetProductService getProductService,
            IDefineDiscountService defineDiscountService,
            IGetHomePageService getHomePageService)
        {
            _createProductService = createProductService;
            _readProductService = readProductService;
            _deleteProductService = deleteProductService;
            _isPublishedUpdateProductService = isPublishedUpdateProductService;
            _updateProductService = updateProductService;
            _updateProductEntityService = updateProductEntityService;
            _getProductService = getProductService;
            _defineDiscountService = defineDiscountService;
            _getHomePageService = getHomePageService;
        }

        [JwtAuthorize("CreateProduct")]
        [HttpPost("Create")]
        public IActionResult Create([FromBody] CreateProductInputDto model)
        {
            var result = _createProductService.CreateProduct(model);
            return Ok(result);
        }

        //[JwtAuthorize("ReadProduct")]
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

        [JwtAuthorize("DefineDiscount")]
        [HttpPost("DefineDiscount")]
        public IActionResult DefineDiscount([FromBody] DefineDiscountInputDto model)
        {
            var result = _defineDiscountService.Define(model);
            return Ok(result);
        }

        [HttpGet("GetProducts")]
        public IActionResult GetProducts([FromQuery] GetHomePageInputDto filter)
        {
            var result = _getHomePageService.GetProducts(filter);
            return Ok(result);
        }
    }
}
