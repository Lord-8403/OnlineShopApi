using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashbordController : ControllerBase
    {
        private readonly IDashbordQuery _dashbord;
        public DashbordController(IDashbordQuery dashbord)
        {
            _dashbord = dashbord;
        }

        [JwtAuthorize("GetDashbord")]
        [HttpGet]
        public IActionResult Dashbord()
        {
            var result = _dashbord.Get();
            return Ok(result);
        }
    }
}
