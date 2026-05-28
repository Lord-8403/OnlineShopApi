using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.AssetServices.Commands.Upload;
using OnlineShopApi.Application.Services.AssetServices.Queries.Get;
using OnlineShopApi.Persistence.Contexts;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IMainContext _mainContext;
        private readonly IUploadAsset _uploadAsset;
        private readonly IGetAssetService _getAsset;
        public AssetController(IUploadAsset uploadAsset, IGetAssetService getAsset, IMainContext mainContext)
        {
            _uploadAsset = uploadAsset;
            _getAsset = getAsset;
            _mainContext = mainContext;
        }

        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public IActionResult Upload([FromForm] UploadAssetInputDto model)
        {
            var result = _uploadAsset.Upload(model);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult Get([FromQuery] GetAssetInputDto model)
        {
            var result = _getAsset.Get(model);
            return Ok(result);
        }
    }
}
