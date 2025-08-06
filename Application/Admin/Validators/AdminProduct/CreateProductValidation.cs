
using Application.Admin.CQRS.Request.AdminProduct;
using FluentValidation;

namespace Application.Admin.Validators.AdminProduct
{
    public class CreateProductValidation : AbstractValidator<CreateProductRequest>
    {
        public CreateProductValidation()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Ürün İsmi Boş Olamaz")
                .NotNull().WithMessage("Ürün İsmi Boş Olamaz")
                .Matches(@"^[a-zA-Z0-9çÇğĞüÜöÖşŞıİ,.\s]*$").WithMessage("Özel Karakter Kullanılamaz");

            RuleFor(x => x.ProductDescription)
                .NotEmpty().WithMessage("Ürün Tanımı Boş Olamaz")
                .NotNull().WithMessage("Ürün Tanımı Boş Olamaz")
                .Matches(@"^[a-zA-Z0-9çÇğĞüÜöÖşŞıİ,.\s]*$").WithMessage("Özel Karakter Kullanılamaz");

            RuleFor(x => x.MainPrice)
                .NotNull().WithMessage("Ürün fiyatı boş olamaz")
                .NotEmpty().WithMessage("Ürün fiyatı boş olamaz")
                .GreaterThan(0).WithMessage("Ürün fiyatı sıfırdan büyük olmalı");

            RuleFor(x => x.DiscountPercentage)
                .GreaterThan(-1).WithMessage("Ürün indirimi negatif olamaz");

            RuleFor(x => x.Stock)
                .GreaterThan(-1).WithMessage("Ürün stoğu negatif olamaz");

            RuleFor(x => x.CategoryId)
               .NotNull().WithMessage("Kategori id'si boş olamaz")
               .NotEmpty().WithMessage("Kategori id'si boş olamaz")
               .GreaterThan(-1).WithMessage("Kategori id'si negatif olamaz");

            RuleFor(x => x.BrandId)
               .NotNull().WithMessage("Marka id'si boş olamaz")
               .NotEmpty().WithMessage("Marka id'si boş olamaz")
               .GreaterThan(-1).WithMessage("Marka id'si negatif olamaz");
        }
    }
}
