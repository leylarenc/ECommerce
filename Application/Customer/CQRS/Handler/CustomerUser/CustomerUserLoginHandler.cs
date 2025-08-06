using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Commons.Tools;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class CustomerUserLoginHandler(IRepository<Account> repository,
        IToken tokenHandler,
        IUserService userService,
        IValidator<CustomerUserLoginRequest> validator
        ) : IRequestHandler<CustomerUserLoginRequest, GenericResponse<CustomerUserLoginDto>>
    {
        // öncelikle client şifre ve email adresini alınmalı request
        // daha sonra gelen request email ile veritabanında get edilmeli.
        //daha sonra has verifaction metdou ile kontrol edildi
        // eğer true ise giriş başarılı diye response dönemeli.
        public async Task<GenericResponse<CustomerUserLoginDto>> Handle(CustomerUserLoginRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate( request );

            if ( !resultValidator.IsValid )
            {
                return new GenericResponse<CustomerUserLoginDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var getData = await repository.GetQuery().SingleOrDefaultAsync(x => x.Email == request.Email, cancellationToken);


            if (getData != null)
            {
                bool isSuccess = HashingHelper.VerifyPasswordHash(request.Password, getData.PasswordHash!, getData.PasswordSalt!); //!->null değil anlamına gelir

                if (isSuccess)
                {
                    //TokenDto emailToken = tokenHandler.CreateAccessToken(1000,getData.Email);
                    TokenDto idToken = tokenHandler.CreateIdAccessToken(1000,getData.AccId);
                    return new GenericResponse<CustomerUserLoginDto>(ResponseType.Success, new CustomerUserLoginDto {Token = idToken});
                }
                    
            }

            return new GenericResponse<CustomerUserLoginDto>(ResponseType.ValidationError, "Kullanıcı adı veya şifreniz yanlış");

        }
    }
}
