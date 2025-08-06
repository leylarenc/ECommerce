
using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerSmartSearch
{
    public class GetSmartSearchDto : IDto
    {
        public string SearchText { get; set; }
        public int SearchId { get; set; }
    }
}
