using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class TokenDto : IDto
    {
        public string AccessToken { get; set; }
        public DateTime Expiration { get; set; }
    }
}
