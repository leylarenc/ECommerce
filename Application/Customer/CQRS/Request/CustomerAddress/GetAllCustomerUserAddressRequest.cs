using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Customer.CQRS.Request.CustomerAddress
{
    public class GetAllCustomerUserAddressRequest : IRequest<GenericResponse<List<GetAllCustomerUserAddressDto>>>
    {
    }
}
