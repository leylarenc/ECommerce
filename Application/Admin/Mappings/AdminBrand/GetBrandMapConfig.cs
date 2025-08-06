
using Application.Admin.CQRS.Dto.AdminBrand;
using Application.Commons.Tools;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Admin.Mappings.AdminBrand
{
    public class GetBrandMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Brand, GetAllBrandDto>()
                .Map(dest => dest.BrandName, src => src.BrandName)
                .Map(dest => dest.ContentType, src => FileHelper.GetContentType(src.FileName))
                .Map(dest => dest.Base64Image, src =>
                    $"data:{FileHelper.GetContentType(src.FileName)};base64,{Convert.ToBase64String(src.BrandLogo)}"); ;
        }
    }
}
