using Application.Admin.CQRS.Dto.AdminImage.ProductImage;
using Application.Commons.Response;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Admin.CQRS.Request.AdminImage.ProductImage
{
    public class UploadProductImagesRequest : IRequest<GenericResponse<UploadProductImagesDto>>
    {
        public required int ProductId { get; set; }
        public required List<IFormFile> ProductImgFile { get; set; } = new();
    }
}
