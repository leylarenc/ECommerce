using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using Application.Customer.CQRS.Request.CustomerAddress;
using Domain.EfCoreModels;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerAdress
{
    public class GetCityHandler(IRepository<City> repository) : IRequestHandler<GetCityRequest, GenericResponse<List<GetCityDto>>>
    {
        public async Task<GenericResponse<List<GetCityDto>>> Handle(GetCityRequest request, CancellationToken cancellationToken)
        {
            var getData = await repository.GetQuery().ToListAsync(cancellationToken);

            var dto = getData.Adapt<List<GetCityDto>>();

            return new GenericResponse<List<GetCityDto>>(ResponseType.Success, dto);
        }
    }
}
