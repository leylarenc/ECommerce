using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using FluentValidation;
using MediatR;

namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class CreateCustomerUserHandler(IRepository<Account> repository,
        IValidator<CreateCustomeruserRequest> validator) 
        : IRequestHandler<CreateCustomeruserRequest, GenericResponse<CreateCusmerUserDto>> 
    {
        public async Task<GenericResponse<CreateCusmerUserDto>> Handle(CreateCustomeruserRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateCusmerUserDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            //if (request.Password != request.PasswordConfirm)
            //{
            //    return new GenericResponse<CreateCusmerUserDto>(ResponseType.ValidationError, "Şifreler eşleşmiyor");
            //}
            //static metodları sınıf içerisinde direkt olarak kullanabiliriz
            HashingHelper.CreatedPasswordHash(request.Password,out var passwordHash, out var passwordSalt);

            var createData = new Account
            {
                CreatedAt = DateOnly.FromDateTime(DateTime.Now),
                Email = request.Email,
                FirstName = request.UserName,
                LastName = request.Surname,
                PhoneNo = request.PhoneNo,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            };


            await repository.CreateAsyns(createData);

            return new GenericResponse<CreateCusmerUserDto>(ResponseType.Success, "Kullanıcı başarıyla oluşturulmuştur");

        }


    }
}
