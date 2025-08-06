using Application.Admin.CQRS.Request.AdminBrand;
using FluentValidation;

namespace Application.Admin.Validators.AdminBrand
{
    public class CreateBrandValidation : AbstractValidator<CreateBrandRequest>
    {
        public CreateBrandValidation()
        {
            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage("Kategori İsmi Boş Olamaz")
                .NotNull().WithMessage("Kategori İsmi Boş Olamaz");
        }
    }
}
