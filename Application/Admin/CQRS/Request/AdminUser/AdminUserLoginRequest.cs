using Application.Admin.CQRS.Dto.AdminUser;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminUser
{
    public class AdminUserLoginRequest : IRequest<GenericResponse<AdminUserLoginDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
