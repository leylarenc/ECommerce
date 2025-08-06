
using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminImage.BrandImage
{
    public class UploadBrandLogoDto : IDto
    {
        public int BrandId { get; set; }
        public string LogoUrl { get; set; }
        public string FileName { get; set; }
    }
}
