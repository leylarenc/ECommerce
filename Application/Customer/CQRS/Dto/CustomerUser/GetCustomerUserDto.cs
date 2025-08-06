using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class GetCustomerUserDto : IDto
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNo { get; set; }

        public DateOnly CreatedAt { get; set; }
    }
}
