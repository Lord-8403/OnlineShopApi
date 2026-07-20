using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.AssetServices.Commands.Upload;
using OnlineShopApi.Application.Services.AssetServices.Queries.Get;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IUploadAsset _uploadAsset;
        private readonly IGetAssetService _getAsset;
        private readonly IReadAllAssetsService _readAllAssetsService;
        public AssetController(IUploadAsset uploadAsset,
            IGetAssetService getAsset,
            IReadAllAssetsService readAllAssetsService)
        {
            _uploadAsset = uploadAsset;
            _getAsset = getAsset;
            _readAllAssetsService = readAllAssetsService;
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

        [JwtAuthorize("ReadAllAssets")]
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var result = _readAllAssetsService.AllAssets();
            return Ok(result);
        }
    }
}
