
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using Domain.EfCoreModels;
using Mapster;

namespace Application.Customer.Mappings.CustomerSearch
{
    public class GetSmartSearchMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<SmartSearch, GetSmartSearchDto>()
                .Map(dest => dest.SearchText, src => src.SearchText)
                .Map(dest => dest.SearchId, src => src.SmrtSearchId);
        }
    }
}
