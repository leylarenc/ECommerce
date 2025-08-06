using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using Application.Customer.CQRS.Request.CustomerAddress;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;

namespace Application.Customer.CQRS.Handler.CustomerAdress
{
    public class CreateCustomerUserAddress(IRepository<Address> repository, IValidator<CreateCustomerUserAddressRequest> validator, IToken tokenHandler, IUserService userService) : IRequestHandler<CreateCustomerUserAddressRequest, GenericResponse<CreateCustomerUserAddressDto>>
    {
        public async Task<GenericResponse<CreateCustomerUserAddressDto>> Handle(CreateCustomerUserAddressRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateCustomerUserAddressDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
            var userId = userService.GetUserId();

            var createData = new Address
            {
                AccId = int.Parse(userId),
                AddressName = request.AddressName,
                AddressDescription = request.AddressDescription,
                CityId = request.CityId,
                TownId = request.TownId
            };
            await repository.CreateAsyns(createData);

            return new GenericResponse<CreateCustomerUserAddressDto>(ResponseType.Success, request.AddressName + " isimli adresiniz başarıyla oluşturulmuştur");
        }
    }
}
