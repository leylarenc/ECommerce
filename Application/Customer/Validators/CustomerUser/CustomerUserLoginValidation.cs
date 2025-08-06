using Application.Customer.CQRS.Request.CustomerUser;
using FluentValidation;

namespace Application.Customer.Validators.CustomerUser
{
    public class CustomerUserLoginValidation : AbstractValidator<CustomerUserLoginRequest>
    {
        public CustomerUserLoginValidation()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email adresi boş olamaz");

            RuleFor(x => x.Email).EmailAddress().WithMessage("Email formatınız yanlıştır");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifreniz boş olamaz");

            RuleFor(x => x.Password).NotNull().WithMessage("Şifreniz boş olamaz");
        }
    }
}
