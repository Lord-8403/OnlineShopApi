using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.Auth.ForgotPass;
using OnlineShopApi.Application.Services.Auth.Login;
using OnlineShopApi.Application.Services.Auth.LogoutService;
using OnlineShopApi.Application.Services.Auth.SignUp;
using System.Security.Claims;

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
        private readonly IMe _me;
        private readonly ISignUpService _signUpService;
        public AuthController(IGetRefreshToken getRefreshToken,
            ILoginService loginService,
            ILogoutService logoutService,
            IForgotPassService forgotPassService,
            IMe me,
            ISignUpService signUpService)
        {
            _getRefreshToken = getRefreshToken;
            _loginService = loginService;
            _logoutService = logoutService;
            _forgotPassService = forgotPassService;
            _me = me;
            _signUpService = signUpService;
        }

        [HttpPost("GetRefreshToken")]
        public IActionResult GetRefreshToken([FromBody] string accessToken)
        {
            var result = _getRefreshToken.GetRefresh(accessToken);
            return Ok(result);
        }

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

        [JwtAuthorize("Me")]
        [HttpGet("Me")]
        public IActionResult AuthMe()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "UserId not found in token" });
            }

            var result = _me.AuthMe(userId);
            return Ok(result);
        }

        [HttpPost("SignUp")]
        public IActionResult SignUp(SignUpInputDto model)
        {
            var result = _signUpService.SignUp(model);
            return Ok(result);
        }
    }
}
