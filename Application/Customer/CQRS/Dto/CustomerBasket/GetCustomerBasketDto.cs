using Application.Commons.Interfaces;
using Domain.EfCoreModels;

namespace Application.Customer.CQRS.Dto.CustomerBasket
{
    public class GetCustomerBasketDto : IDto
    {
        public decimal TotalPrice { get; set; }
        public List<BasketDetail> BasketList { get; set; } = new();
    }
    public class BasketDetail : IDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductBrand { get; set; }
        public int CountProduct { get; set; }
        public int Price { get; set; }
        public bool? SelectProduct { get; set; }
        public string ProductMessage { get; internal set; }
    }
}
