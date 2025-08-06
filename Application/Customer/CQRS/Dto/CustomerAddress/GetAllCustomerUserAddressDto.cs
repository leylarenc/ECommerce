using Application.Commons.Interfaces;


namespace Application.Customer.CQRS.Dto.CustomerAddress
{
    public class GetAllCustomerUserAddressDto : IDto
    {
        public string AddressName { get; set; }
        public string AddressDescription { get; set; }
        public int CityId { get; set; }
        public int TownId { get; set; }
    }
}
