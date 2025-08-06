using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerAddress
{
    public class CreateCustomerUserAddressDto : IDto
    {
        public string? Message { get; set; }

    }
}
