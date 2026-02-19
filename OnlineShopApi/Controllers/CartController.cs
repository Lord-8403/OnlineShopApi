using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CartServices.Commands.AddToCart;
using OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity;
using OnlineShopApi.Application.Services.CartServices.Commands.Pay;
using OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart;
using OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart;
using OnlineShopApi.Common.Security;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly IAddToCartService _addToCartService;
        private readonly IPayService _payService;
        private readonly IReadUserCartService _readUserCartService;
        private readonly IChangeQuantityService _changeQuantityService;
        private readonly IRemoveFromCartService _removeFromCartService;

        public CartController(
            IAddToCartService addToCartService,
            IPayService payService,
            IReadUserCartService readUserCartService,
            IChangeQuantityService changeQuantityService,
            IRemoveFromCartService removeFromCartService)
        {
            _addToCartService = addToCartService;
            _payService = payService;
            _readUserCartService = readUserCartService;
            _changeQuantityService = changeQuantityService;
            _removeFromCartService = removeFromCartService;
        }

        //[JwtAuthorize("AddToCart")]
        [HttpPost("AddToCart")]
        public IActionResult AddToCart([FromBody] AddToCartInputDto product)
        {
            var result = _addToCartService.AddToCart(product);
            return Ok(result);
        }

        //[JwtAuthorize("Pay")]
        [HttpPost("Pay")]
        public IActionResult Pay([FromBody] PayInputDto product)
        {
            var result = _payService.Pay(product);
            return Ok(result);
        }

        //[JwtAuthorize("ReadCart")]
        [HttpGet("ReadCart")]
        public IActionResult ReadUserCart([FromQuery] ReadUserCartInputDto id)
        {
            var result = _readUserCartService.ReadUserCart(id);
            return Ok(result);
        }

        //[JwtAuthorize("ChangeQuantity")]
        [HttpPut("ChangeQuantity")]
        public IActionResult ChangeQuantity([FromBody] ChangeQuantityInputDto model)
        {
            var result = _changeQuantityService.ChangeQuantity(model);
            return Ok(result);
        }

        //[JwtAuthorize("RemoveItem")]
        [HttpPost("RemoveItem")]
        public IActionResult RemoveItem([FromBody] RemoveFromCartInputDto input)
        {
            var result = _removeFromCartService.RemoveItem(input);
            return Ok(result);
        }
    }
}
