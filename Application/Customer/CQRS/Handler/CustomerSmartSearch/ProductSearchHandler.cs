
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using Domain.EfCoreModels;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerSmartSearch
{
    public class ProductSearchHandler(IRepository<Product> productRepository,
        IRepository<SmartSearch> searchRepository,
        IValidator<ProductSearchRequest> validator) : IRequestHandler<ProductSearchRequest, GenericResponse<List<ProductSearchDto>>>
    {
        public async Task<GenericResponse<List<ProductSearchDto>>> Handle(ProductSearchRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<List<ProductSearchDto>>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }

            List<Product> productData = new();

            if (!string.IsNullOrWhiteSpace(request.Text))
            {
                productData = await productRepository.GetQuery()
                    .Include(x => x.Brand)
                    .Include(x => x.Category)
                    .Include(x => x.ProductImages)
                    .Where(x => EF.Functions.ILike(x.ProductName, $"%{request.Text}%"))
                    .Paginate(request.Page,1)
                    .ToListAsync(cancellationToken);
            }

            else if (request.SearchId != null)
            {
                // ID varsa: SmartSearch üzerinden filtre
                var searchData = await searchRepository.GetQuery()
                    .Where(x => x.SmrtSearchId == request.SearchId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (searchData is null)
                {
                    return new GenericResponse<List<ProductSearchDto>>(ResponseType.NotFound, "SmartSearch kaydı bulunamadı.");
                }

                var query = productRepository.GetQuery()
                    .Include(x => x.Brand) //include join yapar
                    .Include(x => x.Category)
                    .Include(x => x.ProductImages)
                    .AsQueryable();


                switch (true)
                {
                    case var id when id = searchData.BrandId.HasValue: 
                        {
                            query = query.Where(x => x.BrandId == searchData.BrandId);
                            break;
                        }
                    case var id when id = searchData.CategoryId.HasValue:
                        {
                            query = query.Where(x => x.CategoryId == searchData.CategoryId);
                            break;
                        }
                    case var id when id = searchData.ProductId.HasValue:
                        {
                            query = query.Where(x => x.ProductId == searchData.ProductId);
                            break;
                        }
                    default:
                        {
                            return new GenericResponse<List<ProductSearchDto>>(ResponseType.NotFound, "Eşleşen ürün bulunamadı.");
                        } //return kullanıldığı için break kullanmaya gerek yok
                }

                //bu noktaya kadar DB'den veri almaz, async methodları çağırdıktan sonra yukardaki sorguya uygun verileri çeker.

                productData = await query.Paginate(request.Page,1).ToListAsync(cancellationToken);
            }

            var productDto = productData.Adapt<List<ProductSearchDto>>();
            return new GenericResponse<List<ProductSearchDto>>(ResponseType.Success, productDto);
        }
    }
}
