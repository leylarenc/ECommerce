
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerBasket
{
    public class AddToBasketRequest : IRequest<GenericResponse<AddToBasketDto>>
    {
        public int ProductId { get; set; }
    }
}
