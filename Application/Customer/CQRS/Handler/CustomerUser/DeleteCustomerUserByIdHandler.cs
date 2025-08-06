using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class DeleteCustomerUserByIdHandler(IRepository<Account> repository, IValidator<DeleteCustomerUserByIdRequest> validator) : IRequestHandler<DeleteCustomerUserByIdRequest, GenericResponse<DeleteCustomerUserByIdDto>>
    {
        public async Task<GenericResponse<DeleteCustomerUserByIdDto>> Handle(DeleteCustomerUserByIdRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);

            if (!resultValidator.IsValid)
            {
                return new GenericResponse<DeleteCustomerUserByIdDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var delData = await repository.GetQuery().SingleOrDefaultAsync(x => x.AccId == request.Id, cancellationToken);

            if (delData == null)
            {
                return new GenericResponse<DeleteCustomerUserByIdDto>(ResponseType.NotFound, "Kullanıcı bulunamadı.");
            }

            await repository.SaveChangesAsync(delData);

            return new GenericResponse<DeleteCustomerUserByIdDto>(ResponseType.Success, "Kullanıcı başarılı bir şekilde silinmiştir.");
        }
    }
}
