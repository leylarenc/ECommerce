using Application.Admin.CQRS.Dto.AdminBrand;
using Application.Admin.CQRS.Dto.AdminCategory;
using Application.Admin.CQRS.Request.AdminBrand;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using FluentValidation;
using MediatR;

namespace Application.Admin.CQRS.Handler.AdminBrand
{
    public class CreateBrandHandler(IRepository<Brand> repository, IValidator<CreateBrandRequest> validator) : IRequestHandler<CreateBrandRequest, GenericResponse<CreateBrandDto>>
    {
        public async Task<GenericResponse<CreateBrandDto>> Handle(CreateBrandRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);

            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateBrandDto>
                    (ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var createData = new Brand
            {
                BrandName = request.BrandName,
                BrandLogo = request.BrandLogo
            };

            await repository.CreateAsyns(createData);

            return new GenericResponse<CreateBrandDto>(ResponseType.Success, "Başarılı");
        }
    }
}
