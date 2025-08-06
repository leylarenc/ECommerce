using Application.Customer.CQRS.Request.CustomerUser;
using FluentValidation;

namespace Application.Customer.Validators.CustomerUser
{
    public class DeleteCustomerUserByIdValidation : AbstractValidator<DeleteCustomerUserByIdRequest>
    {
        public DeleteCustomerUserByIdValidation()
        {
            RuleFor(x => x.Id)
                .NotNull().WithMessage("Id zorunludur")
                .NotEmpty().WithMessage("Id zorunludur");
        }
    }
}
