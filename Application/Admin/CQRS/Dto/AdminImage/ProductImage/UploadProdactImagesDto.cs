
using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminImage.ProductImage
{
    public class UploadProductImagesDto : IDto
    {
        public int ProductId { get; set; }
        //public List<string> ImgUrl { get; set; }
        public List<string> FileName { get; set; }
    }
}
