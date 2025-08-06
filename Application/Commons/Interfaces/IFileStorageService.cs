
using Microsoft.AspNetCore.Http;

namespace Application.Commons.Interfaces
{
    public interface IFileStorageService 
    {
        Task<string> SaveBrandLogoAsync(IFormFile file);
        Task<string> SaveProductImageAsync(IFormFile file);
        Task<byte[]> ConvertToByteAsync(IFormFile file);
    }
}
