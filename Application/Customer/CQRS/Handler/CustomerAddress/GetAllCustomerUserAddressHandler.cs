using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using Application.Customer.CQRS.Request.CustomerAddress;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerAdress
{
    public class GetAllCustomerUserAddressHandler(IRepository<Address> repository,
        IUserService userService,
        IToken token) : IRequestHandler<GetAllCustomerUserAddressRequest,GenericResponse<List<GetAllCustomerUserAddressDto>>>
    {
        public async Task<GenericResponse<List<GetAllCustomerUserAddressDto>>> Handle(GetAllCustomerUserAddressRequest request, CancellationToken cancellationToken)
        {
            var userId = userService.GetUserId();

            var getData = await repository.GetQuery().Where(x => x.AccId == int.Parse(userId)).ToListAsync(cancellationToken);

            if (getData.Count == 0)
            {
                return new GenericResponse<List<GetAllCustomerUserAddressDto>>(ResponseType.NotFound, "kullanıcı veya kayıtlı adres bulunamamıştır");
            }

            var dto = getData.Adapt<List<GetAllCustomerUserAddressDto>>();

            return new GenericResponse<List<GetAllCustomerUserAddressDto>>(ResponseType.Success, dto);
        }
    }
}
