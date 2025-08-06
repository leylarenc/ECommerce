
using Application.Admin.CQRS.Dto.AdminBrand;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminBrand
{
    public class GetAllBrandRequest : IRequest<GenericResponse<List<GetAllBrandDto>>>
    {

    }
}
