
using Application.Admin.CQRS.Dto.AdminProduct;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminProduct
{
    public class CreateProductRequest : IRequest<GenericResponse<CreateProductDto>>
    {
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal MainPrice { get; set; }
        public decimal DisplayPrice { get; set; }
        public int? DiscountPercentage { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public bool Issale { get; set; }
    }
}
