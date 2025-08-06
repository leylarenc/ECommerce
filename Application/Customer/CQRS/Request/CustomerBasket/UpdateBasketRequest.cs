
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using MediatR;

namespace Application.Customer.CQRS.Request.CustomerBasket
{
    public class UpdateBasketRequest : IRequest<GenericResponse<UpdateBasketDto>>
    {
        public int ProductId { get; set; }
        public bool SelectProduct { get; set; }

        public UpdateBasketRequest(bool select, int id)
        {
            this.ProductId = id;
            this.SelectProduct = select;
        }
    }
}
