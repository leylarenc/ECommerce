using Application.Commons.Interfaces;
using Application.Customer.CQRS.Dto.CustomerUser;

namespace Application.Admin.CQRS.Dto.AdminUser
{
    public class AdminUserLoginDto : IDto
    {
        public string Message { get; set; }
        public TokenDto Token { get; set; }
    }
}
