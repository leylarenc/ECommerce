
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerSmartSearch
{
    public class ProductSearchRequest : IRequest<GenericResponse<List<ProductSearchDto>>>
    {
        public string? Text { get; set; }
        public int? SearchId { get; set; }
        public int Page { get; set; }

        public ProductSearchRequest(string? search, int? id, int page)
        {
            this.Text = search;
            this.SearchId = id;
            this.Page = page;
        }
    }
}
