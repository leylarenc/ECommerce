
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerSmartSearch
{
    public class GetSmartSearchRequest : IRequest<GenericResponse<List<GetSmartSearchDto>>>
    {
        public string SearchText;

        public GetSmartSearchRequest(string search)
        {
            this.SearchText = search;
        }

    }
}
