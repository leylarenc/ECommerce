using Microsoft.AspNetCore.Http;
using Application.Admin.CQRS.Dto.AdminImage.BrandImage;
using Application.Admin.CQRS.Request.AdminImage.BrandImage;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Admin.CQRS.Handler.AdminImage.BrandImage
{
    public class UploadBrandLogoHandler(IRepository<Brand> repository,
        IFileStorageService fileStorage) : IRequestHandler<UploadBrandLogoRequest, GenericResponse<UploadBrandLogoDto>>
    {
        public async Task<GenericResponse<UploadBrandLogoDto>> Handle(UploadBrandLogoRequest request, CancellationToken cancellationToken)
        {
            var brandData = await repository.GetQuery().FirstOrDefaultAsync(x => x.BrandId == request.BrandId, cancellationToken);
            if (brandData == null)
            {
                return new GenericResponse<UploadBrandLogoDto>(Commons.Enums.ResponseType.NotFound, "Marka bulunamadı");
            }
            if(request.LogoFile == null || request.LogoFile.Length == 0)
            {
                return new GenericResponse<UploadBrandLogoDto>(Commons.Enums.ResponseType.ValidationError, "Dosya boş gönderildi");
            } 
            var fileName = await fileStorage.SaveBrandLogoAsync(request.LogoFile);
            var logoBytes = await fileStorage.ConvertToByteAsync(request.LogoFile);
            brandData.BrandLogo = logoBytes;
            brandData.FileName = fileName;
            await repository.UpadateAsync(brandData);
            var dto = new UploadBrandLogoDto
            {
                LogoUrl = $"/BrandsLogo/{fileName}",
                FileName = fileName,
                BrandId = brandData.BrandId
            };
            return new GenericResponse<UploadBrandLogoDto>(Commons.Enums.ResponseType.Success, dto);
        }
    }
}
