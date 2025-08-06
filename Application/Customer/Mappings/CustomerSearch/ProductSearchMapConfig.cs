
using Application.Commons.Tools;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerSearch
{
    public class ProductSearchMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Product,ProductSearchDto>()
                .Map(dest => dest.ProductName, src => src.ProductName)
                .Map(dest => dest.ProductDescription, src => src.ProductDescription)
                .Map(dest => dest.DisplayPrice, src => src.DisplayPrice)
                .Map(dest => dest.MainPrice, src => src.MainPrice)
                .Map(dest => dest.DiscountPercentage, src => src.DiscountPercentage)
                .Map(dest => dest.Brand, src => src.Brand.BrandName)
                .Map(dest => dest.ImgUrl, src => src.ProductImages.Any() ? $"http://localhost:5088/api/Search/GetImage/{src.ProductImages.First().FileName}" : null);
        }
    }
}
