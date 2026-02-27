using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.Upload
{
    public class FileConfiguration
{
    public string Root { get; set; }

    public Uri ToUri(string path)
    {
        if (Uri.TryCreate(path, UriKind.Absolute, out var def) && def.Scheme == Uri.UriSchemeHttps)
        {
            return def;
        }
        Uri.TryCreate($"{Root}/{path}", UriKind.Absolute, out var uri);
        return uri;
    }
}
}


//namespace OnlineShopApi.Common.Upload
//{
//    public class FileConfiguration
//    {
//        public string BaseUrl { get; set; }   // مثلا https://localhost:5253

//        public Uri ToUri(string relativePath)
//        {
//            if (string.IsNullOrWhiteSpace(relativePath))
//                return null;

//            // اگر از قبل URL کامل بود
//            if (Uri.TryCreate(relativePath, UriKind.Absolute, out var absolute))
//                return absolute;

//            relativePath = relativePath.Replace("\\", "/").TrimStart('/');

//            return new Uri($"{BaseUrl}/{relativePath}");
//        }
//    }
//}

//public class FileConfiguration
//{
//    public string Root { get; set; }
//    public string BaseUrl { get; set; }

//    public Uri ToUri(string relativePath)
//    {
//        if (string.IsNullOrWhiteSpace(relativePath))
//            return null;

//        relativePath = relativePath.Replace("\\", "/").TrimStart('/');

//        return new Uri($"{BaseUrl}/{relativePath}");
//    }
//}