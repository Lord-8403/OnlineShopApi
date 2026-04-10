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

