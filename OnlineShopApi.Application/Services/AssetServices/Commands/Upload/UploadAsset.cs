using Microsoft.AspNetCore.Http;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.AssetServices.Commands.Upload
{
    public class UploadAsset : IUploadAsset
    {
        private readonly IMainContext _mainContext;
        private readonly IUploadFile _upload;
        public UploadAsset(IMainContext mainContext, IUploadFile upload)
        {
            _mainContext = mainContext;
            _upload = upload;
        }

        public UploadAssetOutputDto Upload(UploadAssetInputDto model)
        {
            string fileName = _upload.Upload(model.File, model.FileName, model.Usage, model.AssetType);

            if (fileName is null)
            {
                return new UploadAssetOutputDto
                {
                    IsSuccess = false,
                    AssetId = ""
                };
            }

            var newAsset = new Asset
            {
                Path = fileName,
                AssetType = model.AssetType,
                Usage = model.Usage,
                ContentType = model.File.ContentType
            };

            _mainContext.Assets.Add(newAsset);
            _mainContext.SaveChanges();

            return new UploadAssetOutputDto
            {
                IsSuccess = true,
                AssetId = newAsset.Id
            };
        }
    }

    public class UploadAssetInputDto
    {
        public string FileName { get; set; }
        public IFormFile File { get; set; }
        public AssetType AssetType { get; set; }
        public AssetUsage Usage { get; set; }
    }

    public class UploadAssetOutputDto
    {
        public bool IsSuccess { get; set; }
        public string? AssetId { get; set; }
    }
}
