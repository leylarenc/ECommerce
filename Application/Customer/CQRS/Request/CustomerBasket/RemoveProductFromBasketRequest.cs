
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerBasket
{
    public class RemoveProductFromBasketRequest : IRequest<GenericResponse<RemoveProductFromBasketDto>>
    {
        public int ProductId { get; set; }

        public RemoveProductFromBasketRequest(int id)
        {
            this.ProductId = id;
        }
    }
}
