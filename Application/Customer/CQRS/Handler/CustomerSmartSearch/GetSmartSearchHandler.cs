
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using Application.Customer.CQRS.Dto.CustomerUser;
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using Domain.EfCoreModels;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerSmartSearch
{
    public class GetSmartSearchHandler(IRepository<SmartSearch> repository, IValidator<GetSmartSearchRequest> validator) : IRequestHandler<GetSmartSearchRequest, GenericResponse<List<GetSmartSearchDto>>>
    {
        public async Task<GenericResponse<List<GetSmartSearchDto>>> Handle(GetSmartSearchRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<List<GetSmartSearchDto>>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            var getData = await repository.GetQuery().Where(x => EF.Functions.ILike(x.SearchText, $"%{request.SearchText}%")).ToListAsync(cancellationToken);

            if (getData.Count > 0)
            {
                var dto = getData.Adapt<List<GetSmartSearchDto>>();
                return new GenericResponse<List<GetSmartSearchDto>>(ResponseType.Success, dto);
            }
            return new GenericResponse<List<GetSmartSearchDto>>(ResponseType.NotFound, " Aradığınız kelime bulunamadı");
        }
    }
}
