using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class CustomerUserLoginDto : IDto
    {
        public string Message { get; set; }
        public TokenDto Token { get; set; }
    }
}
