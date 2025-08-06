
using Application.Admin.CQRS.Dto.AdminBrand;
using Application.Admin.CQRS.Request.AdminBrand;
using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Admin.CQRS.Handler.AdminBrand
{
    public class GetAllBrandHandler(IRepository<Brand> repository, IUserService userService) : IRequestHandler<GetAllBrandRequest, GenericResponse<List<GetAllBrandDto>>>
    {
        public async Task<GenericResponse<List<GetAllBrandDto>>> Handle(GetAllBrandRequest request, CancellationToken cancellationToken)
        {
            var userEmail = userService.GetUserEmail();

            var getData = await repository.GetQuery().ToListAsync(cancellationToken);

            if (getData == null)
            {
                return new GenericResponse<List<GetAllBrandDto>>(ResponseType.NotFound, "Marka Bulunamadı");
            }

            var dto = getData.Adapt<List<GetAllBrandDto>>();

            return new GenericResponse<List<GetAllBrandDto>>(ResponseType.Success, dto);
        }
    }
}
