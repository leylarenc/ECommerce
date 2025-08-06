using Application.Customer.CQRS.Dto.CustomerAddress;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerAddress
{
    public class GetTownMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Town, GetTownDto>()
                 .Map(dest => dest.TownName, src => src.TownName)
                 .Map(dest => dest.TownId, src => src.TownId);
        }
    }
}
