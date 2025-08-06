using Application.Customer.CQRS.Dto.CustomerAddress;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerAddress
{
    public class GetAllCustomerUserAddressMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Address, GetAllCustomerUserAddressDto>()
                .Map(dest => dest.AddressName, src => src.AddressName)
                .Map(dest => dest.AddressDescription, src => src.AddressDescription)
                .Map(dest => dest.CityId, src => src.CityId)
                .Map(dest => dest.TownId, src => src.TownId);
        }
    }
}
