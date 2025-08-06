using Application.Admin.CQRS.Dto.AdminCategory;
using Application.Commons.Response;
using MediatR;

namespace Application.Admin.CQRS.Request.AdminItem
{
    public class CreateCategoryRequest : IRequest<GenericResponse<CreateCategoryDto>>
    {
        public int? ParentCategory { get; set; }
        public int CategoryDegree { get; set; }
        public string CategoryName { get; set; }
    }
}
