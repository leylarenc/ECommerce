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
    public class GetTownHandler(IRepository<Town> repository) : IRequestHandler<GetTownRequest, GenericResponse<List<GetTownDto>>>
    {
        public async Task<GenericResponse<List<GetTownDto>>> Handle(GetTownRequest request, CancellationToken cancellationToken)
        {

            var getData = await repository.GetQuery().Where(x => x.CityId == request.CityId).ToListAsync(cancellationToken);

            var dto = getData.Adapt<List<GetTownDto>>();

            return new GenericResponse<List<GetTownDto>>(ResponseType.Success, dto);
        }
    }
}
