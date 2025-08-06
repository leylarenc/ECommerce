using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Customer.CQRS.Request.CustomerUser
{
    public class CustomerUserLoginRequest : IRequest<GenericResponse<CustomerUserLoginDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
