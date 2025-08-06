
using Application.Admin.CQRS.Dto.AdminImage.BrandImage;
using Application.Admin.CQRS.Dto.AdminImage.ProductImage;
using Application.Admin.CQRS.Request.AdminImage.ProductImage;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Admin.CQRS.Handler.AdminImage.ProductImages
{
    internal class UploadProductImageHandler(IRepository<ProductImage> imageRepository, 
        IFileStorageService fileStorage,
        IRepository<Product> productRepository) : IRequestHandler<UploadProductImagesRequest, GenericResponse<UploadProductImagesDto>>
    {
        public async Task<GenericResponse<UploadProductImagesDto>> Handle(UploadProductImagesRequest request, CancellationToken cancellationToken)
        {
            var productData = await productRepository.GetQuery().FirstOrDefaultAsync(x => x.ProductId == request.ProductId, cancellationToken);
            if (productData != null)
            {
                if (request.ProductImgFile == null || request.ProductImgFile.Count == 0)
                {
                    return new GenericResponse<UploadProductImagesDto>(Commons.Enums.ResponseType.ValidationError, "Dosya boş gönderildi");
                }
                var fileNames = new List<string>();
                var productImages = new List<ProductImage>();
                foreach (var imageFile in request.ProductImgFile)
                {
                    var fileName = await fileStorage.SaveProductImageAsync(imageFile);
                    var imgBytes = await fileStorage.ConvertToByteAsync(imageFile);
                    var productImage = new ProductImage
                    {
                        ProductId = request.ProductId,
                        FileName = fileName,
                        Images = imgBytes
                    };
                    productImages.Add(productImage);
                    fileNames.Add(fileName);
                }
                await imageRepository.CreateManyAsyns(productImages);
                var dto = new UploadProductImagesDto { FileName = fileNames, ProductId = productData.ProductId };
                return new GenericResponse<UploadProductImagesDto>(Commons.Enums.ResponseType.Success, dto);
            }
            return new GenericResponse<UploadProductImagesDto>(Commons.Enums.ResponseType.ValidationError, "Aradığınız ürün bulunamadı");
        }
    }
}
