using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerUser
{
    public class CreateCustomeruserRequest :IRequest<GenericResponse<CreateCusmerUserDto>>
    {
        public string UserName { get; set; }
        public string Surname { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PasswordConfirm { get; set; }

    }
}
