using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.Auth.ForgotPass;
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
        private readonly IForgotPassService _forgotPassService;
        public AuthController(IGetRefreshToken getRefreshToken,
            ILoginService loginService,
            ILogoutService logoutService,
            IForgotPassService forgotPassService)
        {
            _getRefreshToken = getRefreshToken;
            _loginService = loginService;
            _logoutService = logoutService;
            _forgotPassService = forgotPassService;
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

        [HttpPost("ForgotPassword")]
        public IActionResult ForgotPass([FromBody] ForgotPassInputDto model)
        {
            var result = _forgotPassService.ForgotPass(model);
            return Ok(result);
        }
    }
}
