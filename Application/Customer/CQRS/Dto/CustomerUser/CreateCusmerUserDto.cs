using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class CreateCusmerUserDto : IDto
    {
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
    }
}
