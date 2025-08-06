
using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.Images
{
    public class GetImageDto : IDto
    {
        public MemoryStream ImgUrl { get; set; }
    }
}
