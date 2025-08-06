using Application.Admin.CQRS.Dto.AdminCategory;
using Application.Admin.CQRS.Request.AdminItem;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using FluentValidation;
using MediatR;

namespace Application.Admin.CQRS.Handler.AdminCategory
{
    public class CreateCategoryHandler(IRepository<Category> repository, IValidator<CreateCategoryRequest> validator) : IRequestHandler<CreateCategoryRequest, GenericResponse<CreateCategoryDto>>
    {
        public async Task<GenericResponse<CreateCategoryDto>> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);

            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateCategoryDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var createData = new Category
            { 
                Degree = request.CategoryDegree,
                ParentCategory = request.CategoryDegree > 1 ? request.ParentCategory : null,
                CategoryName = request.CategoryName               
            };

            await repository.CreateAsyns(createData);
            return new GenericResponse<CreateCategoryDto>(ResponseType.Success, "Kategori oluşturulmuştur");
        }
    }
}
