using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerAddress
{
    public class CreateCustomerUserAddressRequest : IRequest<GenericResponse<CreateCustomerUserAddressDto>>
    {
        public string AddressName { get; set; }
        public string AddressDescription { get; set; }
        public int CityId { get; set; }
        public int TownId { get; set; }

    }
}
