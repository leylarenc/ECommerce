using Application.Admin.CQRS.Request.AdminUser;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Admin.Validators.AdminUser
{
    public class AdminUserLoginValidation : AbstractValidator<AdminUserLoginRequest>
    {
        public AdminUserLoginValidation()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email adresi boş olamaz");

            RuleFor(x => x.Email).EmailAddress().WithMessage("Email formatınız yanlıştır");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifreniz boş olamaz");

            RuleFor(x => x.Password).NotNull().WithMessage("Şifreniz boş olamaz");
        }
    }
}
