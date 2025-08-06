using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerUser
{
    public class GetCustomerUserRequest : IRequest<GenericResponse<List<GetCustomerUserDto>>>
    {

    }
}
