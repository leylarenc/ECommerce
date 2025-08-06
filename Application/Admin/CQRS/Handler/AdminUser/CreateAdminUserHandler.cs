using Application.Admin.CQRS.Dto.AdminUser;
using Application.Admin.CQRS.Request.AdminUser;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using Domain.EfCoreModels;
using FluentValidation;
using MediatR;

namespace Application.Admin.CQRS.Handler.AdminUser
{
    public class CreateAdminUserHandler(IRepository<Domain.EfCoreModels.Admin> repository, IValidator<CreateAdminUserRequest> validator) : IRequestHandler<CreateAdminUserRequest, GenericResponse<CreateAdminUserDto>>
    {
        public async Task<GenericResponse<CreateAdminUserDto>> Handle(CreateAdminUserRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);

            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateAdminUserDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
            HashingHelper.CreatedPasswordHash(request.Password, out var passwordHash, out var passwordSalt);

            var createData = new Domain.EfCoreModels.Admin
            {
                Email = request.Email,
                FirstName = request.UserName,
                LastName = request.Surname,
                PhoneNo = request.PhoneNo,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            };


            await repository.CreateAsyns(createData);

            return new GenericResponse<CreateAdminUserDto>(ResponseType.Success, "Kullanıcı başarıyla oluşturulmuştur");

        }
    }
}
