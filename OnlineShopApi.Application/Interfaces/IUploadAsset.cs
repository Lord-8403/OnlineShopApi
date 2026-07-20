using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Services.AssetServices.Commands.Upload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Interfaces
{
    public interface IUploadAsset
    {
        public UploadAssetOutputDto Upload(UploadAssetInputDto model);
    }
}
