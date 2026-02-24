using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardQuery _dashboard;
        public DashboardController(IDashboardQuery dashboard)
        {
            _dashboard = dashboard;
        }

        [JwtAuthorize("GetDashboard")]
        [HttpGet]
        public IActionResult Dashboard()
        {
            var result = _dashboard.Get();
            return Ok(result);
        }
    }
}
