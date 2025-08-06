using Application.Admin.CQRS.Request.AdminUser;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Application.Admin.Validators.AdminUser
{
    public class CreateAdminUserValidation : AbstractValidator<CreateAdminUserRequest>
    {
        public CreateAdminUserValidation()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Kullanıcı İsmi Zorunludur")
                .NotNull().WithMessage("Kullanıcı İsmi Zorunludur");

            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage("Soyismi zorunludur")
                .NotNull().WithMessage("Soyismi zorunludur");

            RuleFor(x => x.PhoneNo)
                .NotEmpty().WithMessage("Telefon numarası zorunludur")
                .NotNull().WithMessage("Telefon numarası zorunludur")
                .Length(14).WithMessage("Telefon numaranız 11 haneli olmalıdır")
                .Matches(new Regex(@"((\(\d{4}-\) ?)|(\d{3}-))?\d{2}-\d{2}")).WithMessage("Telefon numaranızın formatı yanlış");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email adresi boş olamaz")
                .NotNull().WithMessage("Email adresi boş olamaz")
                .EmailAddress().WithMessage("Email formatınız yanlıştır");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifreniz boş olamaz")
                .NotNull().WithMessage("Şifreniz boş olamaz")
                .MinimumLength(6).WithMessage("Şifreniz en az 6 karakterli olmalıdır")
                .Matches("[A-Z]").WithMessage("Şifreniz en az bir büyük harf içermelidir")
                .Matches("[a-z]").WithMessage("Şifreniz en az bir küçük harf içermelidir")
                .Matches("[0-9]").WithMessage("Şifreniz en az bir rakam içermelidir")
                .Matches("[^a-zA-Z0-9]").WithMessage("Şifreniz en az bir karakter içermelidir");

            RuleFor(x => x.PasswordConfirm)
                .NotNull().NotEmpty().WithMessage("Şifre onaylama boş olamaz")
                .Equal(x => x.Password).WithMessage("Şifreniz eşleşmiyor");

        }
    }
}
