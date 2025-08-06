
using Application.Admin.CQRS.Dto.AdminImage.BrandImage;
using Application.Commons.Response;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Admin.CQRS.Request.AdminImage.BrandImage
{
    public class UploadBrandLogoRequest : IRequest<GenericResponse<UploadBrandLogoDto>>
    {
        public int? BrandId { get; set; }
        public IFormFile LogoFile { get; set; }
    }
}
