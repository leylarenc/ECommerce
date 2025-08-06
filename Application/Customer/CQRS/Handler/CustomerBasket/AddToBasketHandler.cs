
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerAddress;
using Application.Customer.CQRS.Dto.CustomerBasket;
using Application.Customer.CQRS.Request.CustomerBasket;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerBasket
{
    public class AddToBasketHandler(IRepository<Basket> basketRepository,
        IRepository<Product> productRepository,
        IToken token,
        IValidator<AddToBasketRequest> validator,
        IUserService userService) : IRequestHandler<AddToBasketRequest, GenericResponse<AddToBasketDto>>
    {
        public async Task<GenericResponse<AddToBasketDto>> Handle(AddToBasketRequest request, CancellationToken cancellationToken)
        {
            var resultValidator = validator.Validate(request);
            if (!resultValidator.IsValid)
            {
                return new GenericResponse<AddToBasketDto>(ResponseType.ValidationError, resultValidator.ConvertToCustomValidationError());
            }
            var userId = userService.GetUserId();
            var countProduct = 1;
            var productData = await productRepository.GetQuery()
                .FirstOrDefaultAsync(x => x.ProductId == request.ProductId && x.Issale == true, cancellationToken);

            var basketData = await basketRepository
                .GetQuery()
                .Where(x => x.ProductId == request.ProductId && x.AccId == int.Parse(userId))
                .FirstOrDefaultAsync(cancellationToken);

            if (basketData != null)
            {
                basketData.CountProduct += 1;
                await basketRepository.UpadateAsync(basketData);
            }
            else if (productData != null && productData.Issale == true)
            {
                var createData = new Basket
                {
                    AccId = int.Parse(userId),
                    SelectProduct = true,
                    ProductId = request.ProductId,
                    CountProduct = 1
                };
                await basketRepository.CreateAsyns(createData);
            }
            else
            {
                return new GenericResponse<AddToBasketDto>(ResponseType.NotFound, "Aradığınız ürün bulunamadı veya satışı yapılmıyor");
            }

            return new GenericResponse<AddToBasketDto>(ResponseType.Success, "ürün başarıyla sepetinize eklenmiştir");
        }
    }
}
