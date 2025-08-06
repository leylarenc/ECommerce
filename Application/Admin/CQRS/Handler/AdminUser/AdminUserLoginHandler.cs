using Application.Admin.CQRS.Dto.AdminUser;
using Application.Admin.CQRS.Request.AdminUser;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using Application.Customer.CQRS.Dto.CustomerUser;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Application.Admin.CQRS.Handler.AdminUser
{
    public class AdminUserLoginHandler(
        IRepository<Domain.EfCoreModels.Admin> repository, 
        IValidator<AdminUserLoginRequest> validator, 
        IUserService userService, 
        IToken tokenHandler) : IRequestHandler<AdminUserLoginRequest, GenericResponse<AdminUserLoginDto>>
    {
        public async Task<GenericResponse<AdminUserLoginDto>> Handle(AdminUserLoginRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);

            if (!resultValidator.IsValid)
            {
                return new GenericResponse<AdminUserLoginDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var getData = await repository.GetQuery().SingleOrDefaultAsync(x => x.Email == request.Email, cancellationToken);


            if (getData != null)
            {
                bool isSuccess = HashingHelper.VerifyPasswordHash(request.Password, getData.PasswordHash!, getData.PasswordSalt!); //!->null değil anlamına gelir

                if (isSuccess)
                {
                    TokenDto token = tokenHandler.CreateIdAccessToken(1000, getData.AdminId);
                    return new GenericResponse<AdminUserLoginDto>(ResponseType.Success, new AdminUserLoginDto { Token = token });
                }

            }

            return new GenericResponse<AdminUserLoginDto>(ResponseType.ValidationError, "Kullanıcı adı veya şifreniz yanlış");

        }
    }
}
