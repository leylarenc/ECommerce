using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class UpdateCustomerUserByIdHandler(IRepository<Account> repository, IValidator<UpdateCustomerUserByIdRequest> validator) : IRequestHandler<UpdateCustomerUserByIdRequest, GenericResponse<UpdateCustomerUserByIdDto>>
    {
        public async Task<GenericResponse<UpdateCustomerUserByIdDto>> Handle(UpdateCustomerUserByIdRequest request, CancellationToken cancellationToken)
        {

            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<UpdateCustomerUserByIdDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var updateData = await repository.GetQuery().SingleOrDefaultAsync(x => x.AccId == request.Id, cancellationToken);


            if (updateData == null) { return new GenericResponse<UpdateCustomerUserByIdDto>(ResponseType.ValidationError, "kullanıcı bulunamadı"); }

            HashingHelper.CreatedPasswordHash(request.Password, out var passwordHash, out var passwordSalt);
            updateData.Email = request.Email;
            updateData.FirstName = request.UserName;
            updateData.LastName = request.Surname;
            updateData.PhoneNo = request.PhoneNo;
            updateData.PasswordHash = passwordHash;
            updateData.PasswordSalt = passwordSalt; 


            await repository.UpadateAsync(updateData);

            return new GenericResponse<UpdateCustomerUserByIdDto>(ResponseType.Success, "Bilgileriniz başarıyla güncellenmiştir");
        }
    }
}
