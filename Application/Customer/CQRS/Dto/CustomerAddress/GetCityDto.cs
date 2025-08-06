using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerAddress
{
    public class GetCityDto : IDto
    {
        public string CityName { get; set; }

        public int CityId { get; set; }
    }
}
