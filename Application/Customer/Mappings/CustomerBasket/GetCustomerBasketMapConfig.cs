
using Application.Customer.CQRS.Dto.CustomerBasket;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerBasket
{
    public class GetCustomerBasketMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Basket, BasketDetail>()
                .Map(dest => dest.SelectProduct, src => (bool)src.Product.Issale ? src.SelectProduct : false)
                .Map(dest => dest.CountProduct, src => (bool)src.Product.Issale ? src.CountProduct : 0)
                .Map(dest => dest.Price, src => (bool)src.Product.Issale ? src.Product.DisplayPrice : 0)
                .Map(dest => dest.ProductName, src => (bool)src.Product.Issale ? src.Product.ProductName : "Satıştan Kaldırıldı")
                .Map(dest => dest.ProductBrand, src => (bool)src.Product.Issale ? src.Product.Brand.BrandName : "-")
                .Map(dest => dest.ProductId, src => src.ProductId);
        }
    }
}
