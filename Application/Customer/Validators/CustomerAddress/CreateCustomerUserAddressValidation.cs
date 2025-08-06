using Application.Customer.CQRS.Request.CustomerAddress;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Customer.Validators.CustomerAddress
{
    public class CreateCustomerUserAddressValidation : AbstractValidator<CreateCustomerUserAddressRequest>
    {
        public CreateCustomerUserAddressValidation()
        {
            RuleFor(x => x.AddressName)
                .NotEmpty().WithMessage("Adres İsmi Boş Olamaz")
                .NotNull().WithMessage("Adres İsmi Boş Olamaz");
            RuleFor(x => x.AddressDescription)
                .NotEmpty().WithMessage("Adres Tarifi Boş Olamaz")
                .NotNull().WithMessage("Adres Tarifi Boş Olamaz");
            RuleFor(x => x.CityId)
                .NotEmpty().WithMessage("City Id Boş Olamaz")
                .NotNull().WithMessage("City Id Boş Olamaz");
            RuleFor(x => x.TownId)
                .NotEmpty().WithMessage("Town Id Boş Olamaz")
                .NotNull().WithMessage("Town Id Boş Olamaz");
        }
    }
}
