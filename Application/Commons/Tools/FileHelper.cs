
using Microsoft.AspNetCore.StaticFiles;

namespace Application.Commons.Tools
{
    public static class FileHelper
    {
        public static string GetContentType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            return provider.TryGetContentType(fileName, out var contentType)
                ? contentType
                : "application/octet-stream";
        }
    }
}
