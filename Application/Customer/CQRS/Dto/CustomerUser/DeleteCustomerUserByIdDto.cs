using Application.Commons.Interfaces;


namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class DeleteCustomerUserByIdDto : IDto
    {
        public string? Message { get; set; }

        public bool IsSuccess { get; set; }
    }
}
