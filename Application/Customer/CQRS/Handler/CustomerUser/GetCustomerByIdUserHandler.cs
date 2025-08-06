using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class GetCustomerUserByIdHandler(IRepository<Account> repository,
        IUserService userService,
        IValidator<GetCustomerByIdUserRequest> validator) 
        : IRequestHandler<GetCustomerByIdUserRequest, GenericResponse<GetCustomerByIdUserDto>>
    {
        public async Task<GenericResponse<GetCustomerByIdUserDto>> Handle(GetCustomerByIdUserRequest request, CancellationToken cancellationToken)
        {
           var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<GetCustomerByIdUserDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
         /*var userEmail = userService.GetUserEmail()*/;
            var getData = await repository.GetQuery().SingleOrDefaultAsync(x => x.AccId == request.AccId, cancellationToken);

            if (getData == null)
            {
                return new GenericResponse<GetCustomerByIdUserDto>(ResponseType.NotFound, "Kullanıcı bulunamadı");
            }

            var dto = getData.Adapt<GetCustomerByIdUserDto>();

            return new GenericResponse<GetCustomerByIdUserDto>(ResponseType.Success, dto);
        }
    }

}
