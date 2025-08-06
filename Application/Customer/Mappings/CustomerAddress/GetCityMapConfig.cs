using Application.Customer.CQRS.Dto.CustomerAddress;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerAddress
{
    public class GetCityMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<City, GetCityDto>()
                 .Map(dest => dest.CityName, src => src.CityName)
                 .Map(dest => dest.CityId, src => src.CityId);
                
        }
    }
}
