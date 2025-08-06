using Application.Admin.CQRS.Dto.AdminUser;
using Application.Admin.CQRS.Request.AdminUser;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Admin.CQRS.Handler.AdminUser
{
    public class UpdateAdminUserByIdHandler(IRepository<Domain.EfCoreModels.Admin> repository, IValidator<UpdateAdminUserByIdRequest> validator) : IRequestHandler<UpdateAdminUserByIdRequest, GenericResponse<UpdateAdminUserByIdDto>>
    {
        public async Task<GenericResponse<UpdateAdminUserByIdDto>> Handle(UpdateAdminUserByIdRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<UpdateAdminUserByIdDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
            var updateData = await repository.GetQuery().SingleOrDefaultAsync(x => x.AdminId == request.Id, cancellationToken);


            if (updateData == null) { return new GenericResponse<UpdateAdminUserByIdDto>(ResponseType.ValidationError, "kullanıcı bulunamadı"); }

            HashingHelper.CreatedPasswordHash(request.Password, out var passwordHash, out var passwordSalt);
            updateData.Email = request.Email;
            updateData.FirstName = request.UserName;
            updateData.LastName = request.Surname;
            updateData.PhoneNo = request.PhoneNo;
            updateData.PasswordHash = passwordHash;
            updateData.PasswordSalt = passwordSalt;


            await repository.UpadateAsync(updateData);

            return new GenericResponse<UpdateAdminUserByIdDto>(ResponseType.Success, "Bilgileriniz başarıyla güncellenmiştir");
        }
    }
}
