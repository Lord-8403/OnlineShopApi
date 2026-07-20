using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CartServices.Commands.AddToCart;
using OnlineShopApi.Application.Services.CartServices.Commands.ChangeQuantity;
using OnlineShopApi.Application.Services.CartServices.Commands.Pay;
using OnlineShopApi.Application.Services.CartServices.Commands.RemoveFromCart;
using OnlineShopApi.Application.Services.CartServices.Commands.UpdateOrderStatus;
using OnlineShopApi.Application.Services.CartServices.Queries.GetOrderItems;
using OnlineShopApi.Application.Services.CartServices.Queries.GetPayStatus;
using OnlineShopApi.Application.Services.CartServices.Queries.GetUserCart;
using OnlineShopApi.Application.Services.CartServices.Queries.ReadAllOrders;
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
        private readonly IGetUserOrdersService _getUserOrdersService;
        private readonly IGetOrderItemsService _getOrderItemsService;
        private readonly IUpdateOrderStatusService _updateOrderStatusService;
        private readonly IReadAllOrdersService _readAllOrdersService;

        public CartController(
            IAddToCartService addToCartService,
            IPayService payService,
            IReadUserCartService readUserCartService,
            IChangeQuantityService changeQuantityService,
            IRemoveFromCartService removeFromCartService,
            IGetUserOrdersService getUserOrdersService,
            IGetOrderItemsService getOrderItemsService,
            IUpdateOrderStatusService updateOrderStatusService,
            IReadAllOrdersService readAllOrdersService)
        {
            _addToCartService = addToCartService;
            _payService = payService;
            _readUserCartService = readUserCartService;
            _changeQuantityService = changeQuantityService;
            _removeFromCartService = removeFromCartService;
            _getUserOrdersService = getUserOrdersService;
            _getOrderItemsService = getOrderItemsService;
            _updateOrderStatusService = updateOrderStatusService;
            _readAllOrdersService = readAllOrdersService;
        }

        [JwtAuthorize("AddToCart")]
        [HttpPost("AddToCart")]
        public IActionResult AddToCart([FromBody] AddToCartInputDto product)
        {
            var result = _addToCartService.AddToCart(product);
            return Ok(result);
        }

        [JwtAuthorize("Pay")]
        [HttpPost("Pay")]
        public IActionResult Pay([FromBody] PayInputDto product)
        {
            var result = _payService.Pay(product);
            return Ok(result);
        }

        [JwtAuthorize("ReadCart")]
        [HttpGet("ReadCart")]
        public IActionResult ReadUserCart([FromQuery] ReadUserCartInputDto id)
        {
            var result = _readUserCartService.ReadUserCart(id);
            return Ok(result);
        }

        [JwtAuthorize("ChangeQuantity")]
        [HttpPut("ChangeQuantity")]
        public IActionResult ChangeQuantity([FromBody] ChangeQuantityInputDto model)
        {
            var result = _changeQuantityService.ChangeQuantity(model);
            return Ok(result);
        }

        [JwtAuthorize("RemoveItem")]
        [HttpPost("RemoveItem")]
        public IActionResult RemoveItem([FromBody] RemoveFromCartInputDto input)
        {
            var result = _removeFromCartService.RemoveItem(input);
            return Ok(result);
        }

        [HttpGet("GetOrders")]
        public IActionResult GetOrder([FromQuery] GetUserOrdersInputDto input)
        {
            var result = _getUserOrdersService.Get(input);
            return Ok(result);
        }

        [HttpGet("GetOrderItems")]
        public IActionResult GetOrderItems([FromQuery] GetOrderItemsInputDto input)
        {
            var result = _getOrderItemsService.Get(input);
            return Ok(result);
        }

        [JwtAuthorize("UpdateOrderStatus")]
        [HttpPut("UpdateOrderStatus")]
        public IActionResult UpdateOrderStatus([FromBody] UpdateOrderStatusInputDto model)
        {
            var result = _updateOrderStatusService.UpdateOrderStatus(model);
            return Ok(result);
        }

        [JwtAuthorize("ReadAllOrders")]
        [HttpGet("ReadAllOrders")]
        public IActionResult ReadAllOrders([FromQuery] ReadAllOrdersInputDto model)
        {
            var result = _readAllOrdersService.Orders(model);
            return Ok(result);
        }
    }
}
