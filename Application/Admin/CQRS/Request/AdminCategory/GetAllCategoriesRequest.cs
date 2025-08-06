
using Application.Admin.CQRS.Dto.AdminCategory;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminCategory
{
    public class GetAllCategoriesRequest : IRequest<GenericResponse<List<GetAllCategoriesDto>>>
    {
    }
}
