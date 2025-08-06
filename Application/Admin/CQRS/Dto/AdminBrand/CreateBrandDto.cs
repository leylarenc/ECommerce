using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminBrand
{
    public class CreateBrandDto : IDto
    {
        public string Message { get; set; }
    }
}
