using Application.Customer.CQRS.Request.CustomerUser;
using FluentValidation;


namespace Application.Customer.Validators.CustomerUser
{
    public class GetCustomerByIdUserValidation : AbstractValidator<GetCustomerByIdUserRequest>
    {
        public GetCustomerByIdUserValidation()
        {
            RuleFor(x => x.AccId)
                .NotNull().WithMessage("Id zorunludur")
                .NotEmpty().WithMessage("Id zorunludur");
        }
    }
}
