using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using MediatR;


namespace Application.Customer.CQRS.Request.CustomerUser
{
    public class GetCustomerByIdUserRequest : IRequest<GenericResponse<GetCustomerByIdUserDto>>
    {
        public int AccId { get; set; }

        public GetCustomerByIdUserRequest(int accId)
        {
            AccId = accId;
        }
    }
}
