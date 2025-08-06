using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.Images;
using Application.Customer.CQRS.Request.Images;
using Domain.EfCoreModels;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.Images
{
    public class GetImageHandler(IRepository<Product> repository) : IRequestHandler<GetImagesRequest, GenericResponse<GetImageDto>>
    {
        public async Task<GenericResponse<GetImageDto>> Handle(GetImagesRequest request, CancellationToken cancellationToken)
        {
            var getData = await repository.GetQuery().Include(x => x.ProductImages).Include(x => x.Brand).FirstOrDefaultAsync(x => x.Brand.FileName == request.ImageName || x.ProductImages.Any(x => x.FileName == request.ImageName));
            if (getData == null)
            {
                return new GenericResponse<GetImageDto>(Commons.Enums.ResponseType.NotFound,"Fotoğraf Bulunamadı");
            }
            if (getData.ProductImages.Count > 0)
            {
                var productDto = getData.ProductImages.FirstOrDefault(x => x.FileName == request.ImageName).Images;
                var productMemoryStream = new MemoryStream(productDto);//convert byte to memorystream
                productMemoryStream.Position = 0;
                return new GenericResponse<GetImageDto>(Commons.Enums.ResponseType.Success,new GetImageDto
                {
                    ImgUrl=productMemoryStream
                });
            }
            else
            {
                var brandDto = getData.Brand.BrandLogo;
                var brandMemoryStream = new MemoryStream(brandDto);
                brandMemoryStream.Position = 0;
                return new GenericResponse<GetImageDto>(Commons.Enums.ResponseType.Success, new GetImageDto
                {
                    ImgUrl=brandMemoryStream
                });
            }
        }
    }
}
