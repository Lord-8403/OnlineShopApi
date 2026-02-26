using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.Upload
{
    public class UploadFile : IUploadFile
    {
        private readonly FileConfiguration _configuration;
        public UploadFile(IOptions<FileConfiguration> configuration)
        {
            _configuration = configuration.Value;
        }

        public string Upload(IFormFile file, string fileName, AssetUsage usage, AssetType type)
        {
            try
            {
                string root = Path.Combine(_configuration.Root, usage.ToString(), type.ToString());
                if (!Directory.Exists(root))
                    Directory.CreateDirectory(root);

                string extension = Path.GetExtension(file.FileName);
                string filePath = Path.Combine(usage.ToString(), type.ToString(), fileName + extension);
                using FileStream output = File.Create(Path.Combine(root, fileName + extension));
                file.CopyToAsync(output);
                return filePath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
