using Application.Admin.CQRS.Dto.AdminUser;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminUser
{
    public class CreateAdminUserRequest : IRequest<GenericResponse<CreateAdminUserDto>>
    {
        public string UserName { get; set; }
        public string Surname { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PasswordConfirm { get; set; }
    }
}
