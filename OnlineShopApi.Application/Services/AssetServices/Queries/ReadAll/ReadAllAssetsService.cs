using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.AssetServices.Queries.ReadAll
{
    public class ReadAllAssetsService : IReadAllAssetsService
    {
        private readonly IMainContext _mainContext;
        public ReadAllAssetsService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<List<ReadAllAssetsDto>> AllAssets()
        {
            var result = new GenericResultDto<List<ReadAllAssetsDto>>();

            var assets = _mainContext.Assets.AsQueryable();

            var query = assets.Select(a => new ReadAllAssetsDto
            {
                AssetId = a.Id,
                AssetType = a.AssetType,
                Path = a.Path,
                Usage = a.Usage,
            }).ToList();

            return result.OperationSuccessful(query);
        }
    }

    public class ReadAllAssetsDto
    {
        public string AssetId { get; set; }
        public string Path { get; set; }
        public AssetType AssetType { get; set; }
        public AssetUsage Usage { get; set; }
    }
}
