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
    public class DeleteCustomerUserByIdRequest : IRequest<GenericResponse<DeleteCustomerUserByIdDto>>
    {
        public int Id { get; set; }

        public DeleteCustomerUserByIdRequest(int id)
        {
            Id = id;
        }
    }
}
