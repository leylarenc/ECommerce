
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using FluentValidation;
using MediatR;

namespace Application.Customer.Validators.CustomerSmartSearch
{
    public class ProductSearchValidation : AbstractValidator<ProductSearchRequest>
    {
        public ProductSearchValidation()
        {
            RuleFor(x => x.SearchId)
                .GreaterThan(0)
                .When(x => x.Text == null)
                .WithMessage("SeachId veya Text alnında sadece birini giriniz2!");

            RuleFor(x => x.Text)
                .MinimumLength(1)
                .When(x => !x.SearchId.HasValue)
                .WithMessage("SeachId veya Text alnında sadece birini giriniz1!");

            RuleFor(x => x)
                .Must(x=>!string.IsNullOrWhiteSpace(x.Text)^ x.SearchId.HasValue)
                .WithMessage("SeachId veya Text alnında sadece birini giriniz3!");
            RuleFor(x => x.Page)
                .NotEmpty().WithMessage("Sayfa sayısı giriniz")
                .NotNull().WithMessage("Sayfa sayısı giriniz")
                .GreaterThan(0).WithMessage("Sayfa sayısı giriniz");



        }
        //private bool OnlyOneProvided(ProductSearchRequest request)
        //{
        //    var isTextProvided = !string.IsNullOrWhiteSpace(request.Text);
        //    var isSearchIdProvided = request.SearchId.HasValue;

        //    return isTextProvided ^ isSearchIdProvided; // XOR: yalnızca biri true olmalı
        //}
    }
}
