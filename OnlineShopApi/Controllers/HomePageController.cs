using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.HomePage.Commands.Content;
using OnlineShopApi.Application.Services.HomePage.Commands.DeletePoster;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomePageController : ControllerBase
    {
        private readonly IGetHomePage _getHomePage;
        private readonly IDeletePosterService _deletePosterService;
        private readonly IContentService _contentService;
        public readonly IGetContentService _getContentService;
        public HomePageController(IGetHomePage getHomePage,
            IDeletePosterService deletePosterService,
            IContentService contentService,
            IGetContentService getContentService)
        {
            _getHomePage = getHomePage;
            _deletePosterService = deletePosterService;
            _contentService = contentService;
            _getContentService = getContentService;
        }

        [HttpGet]
        public IActionResult GetHome()
        {
            var result = _getHomePage.GetHome();
            return Ok(result);
        }

        [JwtAuthorize("DeletePoster")]
        [HttpDelete("DeletePoster")]
        public IActionResult DeletePoster([FromQuery] DeletePosterInputDto id)
        {
            var result = _deletePosterService.DeletePoster(id);
            return Ok(result);
        }

        [JwtAuthorize("SetContent")]
        [HttpPost("Content")]
        public IActionResult SetContent([FromBody] ContentInputDto model)
        {
            var result = _contentService.Content(model);
            return Ok(result);
        }

        [HttpGet("GetContent")]
        public IActionResult GetContent()
        {
            var result= _getContentService.GetContent();
            return Ok(result);
        }
    }
}
