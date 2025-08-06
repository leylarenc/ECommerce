using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerAddress
{
    public class GetCityRequest : IRequest<GenericResponse<List<GetCityDto>>>
    {

    }
}
