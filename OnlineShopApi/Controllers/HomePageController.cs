using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomePageController : ControllerBase
    {
        private readonly IGetHomePage _getHomePage;
        public HomePageController(IGetHomePage getHomePage)
        {
            _getHomePage = getHomePage;
        }

        [HttpGet]
        public IActionResult GetHome()
        {
            var result = _getHomePage.GetHome();
            return Ok(result);
        }
    }
}
