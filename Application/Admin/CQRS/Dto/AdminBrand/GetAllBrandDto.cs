
using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminBrand
{
    public class GetAllBrandDto : IDto
    {
        public string BrandName { get; set; }
        public string ContentType { get; set; }
        public string Base64Image { get; set; }
    }
}
