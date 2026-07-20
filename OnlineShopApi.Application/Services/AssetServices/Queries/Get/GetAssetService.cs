using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.AssetServices.Queries.Get
{
    public class GetAssetService : IGetAssetService
    {
        private readonly FileConfiguration _file;
        private readonly IMainContext _mainContext;
        public GetAssetService(IMainContext mainContext, IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public GenericResultDto<GetAssetDto> Get(GetAssetInputDto id)
        {
            var result = new GenericResultDto<GetAssetDto>();

            var asset = _mainContext.Assets.SingleOrDefault(a => a.Id == id.AssetId);

            if (asset is null)
            {
                return result.OperationFailed("عکسی پیدا نشد");
            }

            var dto = new GetAssetDto
            {
                AssetId = asset.Id,
                Path = _file.ToUri(asset.Path),
                AssetType = asset.AssetType,
                Usage = asset.Usage,
            };

            return result.OperationSuccessful(dto);
        }
    }

    public class GetAssetInputDto
    {
            public string AssetId { get; set; }
    }

    public class GetAssetDto
    {
        public string AssetId { get; set; }    
        public Uri Path { get; set; }
        public AssetType AssetType { get; set; }
        public AssetUsage Usage { get; set; }
    }
}
