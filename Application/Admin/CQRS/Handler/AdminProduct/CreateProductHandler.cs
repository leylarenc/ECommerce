
using Application.Admin.CQRS.Dto.AdminProduct;
using Application.Admin.CQRS.Request.AdminProduct;
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Application.Admin.CQRS.Handler.AdminProduct
{
    // repositorilerin ismi genelde {{tabloadı}}Repostiry
    public class CreateProductHandler(IRepository<Product> productRepository,
        IRepository<SmartSearch> smartSearchRepository,
        IRepository<Brand> brandRepository,
        IRepository<Category> categoryRepository,
        IValidator<CreateProductRequest>
        validator,
        IToken token,
        IUserService userService) : IRequestHandler<CreateProductRequest, GenericResponse<CreateProductDto>>
    {
        public async Task<GenericResponse<CreateProductDto>> Handle(CreateProductRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<CreateProductDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
            var userId = userService.GetUserId();

            var createData = new Product
            {
                Createdby = int.Parse(userId),
                ProductName = request.ProductName,
                ProductDescription = request.ProductDescription,
                MainPrice = request.MainPrice,
                DiscountPercentage = request.DiscountPercentage,
                DisplayPrice = request.DisplayPrice,
                Stock = request.Stock,
                CategoryId = request.CategoryId,
                BrandId = request.BrandId,
                Issale = request.Issale
            };

            await productRepository.CreateAsyns(createData);

            // her product için bir smartsearch mutlaka oluşturulmalı.
            // eğer veri tabınında ki smartsearch tablosunda brandId yok ise oluşturulmalı.
            // eğer veri tabınında ki smartsearch tablosunda category id yok ise oluşturulmalı.

            var _list = new List<SmartSearch>();

            var productSearch = new SmartSearch
            {
                ProductId = createData.ProductId,
                SearchText = createData.ProductName
            };

            _list.Add(productSearch);

            var searchData = await smartSearchRepository.GetQuery().Where(x => x.CategoryId == request.CategoryId || x.BrandId == request.BrandId).ToListAsync(cancellationToken);

            bool isBrandMissing = !searchData.Any(x => x.BrandId == request.BrandId);

            if (isBrandMissing)
            {
                var brandName = await brandRepository.GetQuery().Where(x => x.BrandId == request.BrandId).Select(x => x.BrandName).FirstOrDefaultAsync(cancellationToken);

                _list.Add(new SmartSearch
                {
                    BrandId = request.BrandId,
                    SearchText = brandName
                });
            }

            bool isCategoryMissing = !searchData.Any(x => x.CategoryId == request.CategoryId);

            if (isCategoryMissing)
            {
                var categoryName = await categoryRepository.GetQuery().Where(x => x.CategoryId == request.CategoryId).Select(x => x.CategoryName).FirstOrDefaultAsync(cancellationToken);

                _list.Add(new SmartSearch
                {
                    CategoryId = request.CategoryId,
                    SearchText = categoryName
                });
            }


            await smartSearchRepository.CreateManyAsyns(_list);


            return new GenericResponse<CreateProductDto>(ResponseType.Success, "Ürün başarıyla oluşturulmuştur");
        }
    }
}
