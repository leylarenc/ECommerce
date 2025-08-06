
using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminProduct
{
    public class CreateProductDto : IDto
    {
        public string Message { get; set; }
    }
}
