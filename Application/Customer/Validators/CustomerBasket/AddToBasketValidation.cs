
using Application.Customer.CQRS.Request.CustomerBasket;
using FluentValidation;

namespace Application.Customer.Validators.CustomerBasket
{
    public class AddToBasketValidation : AbstractValidator<AddToBasketRequest>
    {
        public AddToBasketValidation()
        {
            RuleFor(x => x.ProductId)
                .NotNull().WithMessage("Ürün Id'si giriniz")
                .NotEmpty().WithMessage("Ürün Id'si giriniz");
        }
    }
}
