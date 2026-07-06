using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.HomePage.Commands.DeletePoster;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomePageController : ControllerBase
    {
        private readonly IGetHomePage _getHomePage;
        private readonly IDeletePosterService _deletePosterService;
        public HomePageController(IGetHomePage getHomePage,
            IDeletePosterService deletePosterService)
        {
            _getHomePage = getHomePage;
            _deletePosterService = deletePosterService;
        }

        [HttpGet]
        public IActionResult GetHome()
        {
            var result = _getHomePage.GetHome();
            return Ok(result);
        }

        [JwtAuthorize("DeletePoster")]
        [HttpDelete("DeletePoster")]
        public IActionResult DeletePoster(DeletePosterInputDto id)
        {
            var result = _deletePosterService.DeletePoster(id);
            return Ok(result);
        }
    }
}
