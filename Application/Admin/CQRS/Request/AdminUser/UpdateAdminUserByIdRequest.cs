using Application.Admin.CQRS.Dto.AdminUser;
using Application.Commons.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Admin.CQRS.Request.AdminUser
{
    public class UpdateAdminUserByIdRequest : IRequest<GenericResponse<UpdateAdminUserByIdDto>>
    {
        public int Id { get; set; }

        public string? UserName { get; set; }
        public string? Surname { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}
