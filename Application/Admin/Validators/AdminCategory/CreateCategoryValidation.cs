
using Application.Admin.CQRS.Request.AdminItem;
using FluentValidation;

namespace Application.Admin.Validators.AdminCategory
{
    public class CreateCategoryValidation : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryValidation()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("Kategori İsmi Boş Olamaz")
                .NotNull().WithMessage("Kategori İsmi Boş Olamaz");
            RuleFor(x => x.CategoryDegree)
                .NotEmpty().WithMessage("Kategori seviyesi giriniz")
                .NotNull().WithMessage("Kategori seviyesi giriniz");
            RuleFor(x => x.ParentCategory)
                 .Must((model, parentCategory) => model.CategoryDegree <= 1 || (parentCategory.HasValue && parentCategory.Value > 0))
                 .WithMessage("Bu kategori bir alt kategoridir, geçerli bir üst kategori ID'si giriniz.");

        }
    }
}
