using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerUser;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Application.Customer.CQRS.Handler.CustomerUser
{
    public class GetCustomerUserHandler(IRepository<Account> repository,
        IUserService userService) : IRequestHandler<GetCustomerUserRequest, GenericResponse<List<GetCustomerUserDto>>>
    {
        public async Task<GenericResponse<List<GetCustomerUserDto>>> Handle(GetCustomerUserRequest request, CancellationToken cancellationToken)
        {
            var userEmail = userService.GetUserEmail();

            var getData = await repository.GetQuery().ToListAsync(cancellationToken);

            if (getData == null)
            {
                return new GenericResponse<List<GetCustomerUserDto>>(ResponseType.NotFound, "Kullanıcı yok");
            }

            var dto = getData.Adapt<List<GetCustomerUserDto>>();

            return new GenericResponse<List<GetCustomerUserDto>>(ResponseType.Success, dto);
        }
    }
}
