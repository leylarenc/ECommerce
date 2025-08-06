
using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerBasket
{
    public class AddToBasketDto : IDto
    {
        public string Message { get; set; }
    }
}
