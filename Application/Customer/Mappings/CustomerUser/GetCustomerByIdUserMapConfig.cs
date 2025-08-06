using Application.Customer.CQRS.Dto.CustomerUser;
using Domain.EfCoreModels;
using Mapster;


namespace Application.Customer.Mappings.CustomerUser
{
    public class GetCustomerByIdUserMapConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Account, GetCustomerByIdUserDto>()
                .Map(dest => dest.PhoneNo, src => src.PhoneNo)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.CreatedAt, src => src.CreatedAt)
                .Map(dest => dest.FirstName, src => src.FirstName)
                .Map(dest => dest.LastName, src => src.LastName);
        }
    }
}
