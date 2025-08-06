using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerAddress
{
    public class GetTownDto : IDto
    {
        public string TownName { get; set; }
        public int TownId { get; set; }
    }
}
