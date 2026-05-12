using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.Auth.Login;
using OnlineShopApi.Application.Services.Auth.LogoutService;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IGetRefreshToken _getRefreshToken;
        private readonly ILoginService _loginService;
        private readonly ILogoutService _logoutService;
        public AuthController(IGetRefreshToken getRefreshToken,
            ILoginService loginService,
            ILogoutService logoutService)
        {
            _getRefreshToken = getRefreshToken;
            _loginService = loginService;
            _logoutService = logoutService;
        }

        [HttpPost("GetRefreshToken")]
        public IActionResult GetRefreshToken([FromBody] string accessToken)
        {
            var result = _getRefreshToken.GetRefresh(accessToken);
            return Ok(result);
        }

        //[JwtAuthorize("Admin")]
        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginInputDto input)
        {
            var result = _loginService.Login(input);
            return Ok(result);
        }

        [HttpPost("Logout")]
        public IActionResult Logout([FromBody] LogoutInputDto input)
        {
            var result = _logoutService.Logout(input);
            return Ok(result);
        }
    }
}
