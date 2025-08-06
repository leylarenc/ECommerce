
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using FluentValidation;

namespace Application.Customer.Validators.CustomerSmartSearch
{
    public class GetSmartSearchValidation : AbstractValidator<GetSmartSearchRequest>
    {
        public GetSmartSearchValidation()
        {
            RuleFor(x => x.SearchText)
                .NotEmpty().WithMessage("Lütfen bir metin giriniz")
                .NotNull().WithMessage("Lütfen bir metin giriniz");
        }
    }
}
