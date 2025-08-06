using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerAddress
{
    public class GetTownRequest : IRequest<GenericResponse<List<GetTownDto>>>
    {
        public int CityId { get; set; }
        public GetTownRequest(int cityId)
        {
            CityId = cityId;
        }
    }
}
