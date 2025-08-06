using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using Application.Customer.CQRS.Dto.CustomerSmartSearch;
using Application.Customer.CQRS.Request.CustomerBasket;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Application.Customer.CQRS.Handler.CustomerBasket
{
    public class GetCustomerBasketHandler(IRepository<Basket> basketRepository,
        IToken token,
        IUserService userService) : IRequestHandler<GetCustomerBasketRequest, GenericResponse<GetCustomerBasketDto>>
    {
        public async Task<GenericResponse<GetCustomerBasketDto>> Handle(GetCustomerBasketRequest request, CancellationToken cancellationToken)
        {
            var userId = int.Parse(userService.GetUserId());


            var basketData = await basketRepository
                .GetQuery()
                .Include(x => x.Product)
                .ThenInclude(x => x.Brand)
                .Where(x => x.AccId == userId)
                .ToListAsync(cancellationToken);

            if (basketData.Count == 0)
            {
                return new GenericResponse<GetCustomerBasketDto>(Commons.Enums.ResponseType.NotFound, "Sepetinizde ürün bulunmamaktadır");
            }

            var totalPrice = basketData
            .Where(x => x.SelectProduct == true && x.Product.Issale == true)
            .Sum(x => x.Product.DisplayPrice * x.CountProduct);

            var dto = basketData.Adapt<List<BasketDetail>>();

            for (int i = 0; i < dto.Count; i++)
            {
                var product = basketData[i].Product;
                if ((bool)!product.Issale)
                {
                    dto[i].ProductMessage = "Bu ürün satıştan kaldırılmıştır.";
                }
            }

            var result = new GetCustomerBasketDto
            {
                BasketList = dto,
                TotalPrice = (decimal)totalPrice
            };

            return new GenericResponse<GetCustomerBasketDto>(ResponseType.Success, result);

        }
    }
}
