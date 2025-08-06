
using Application.Commons.Enums;
using Application.Commons.Extensions;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using Application.Customer.CQRS.Request.CustomerBasket;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Customer.CQRS.Handler.CustomerBasket
{
    public class UpdateBasketHandler(IRepository<Basket> repository,
        IToken token,
        IUserService userService) : IRequestHandler<UpdateBasketRequest, GenericResponse<UpdateBasketDto>>
    {
        public async Task<GenericResponse<UpdateBasketDto>> Handle(UpdateBasketRequest request, CancellationToken cancellationToken)
        {
            var userId = int.Parse(userService.GetUserId());


            var basketData = await repository
                .GetQuery()
                .Where(x => x.AccId == userId)
                .ToListAsync(cancellationToken);
            if (basketData == null)
            {
                return new GenericResponse<UpdateBasketDto>(Commons.Enums.ResponseType.NotFound, "Sepetinizde ürün bulunmamaktadır");
            }
            else if (request.SelectProduct != null)
            {
                var updateItem = basketData.FirstOrDefault(x => x.ProductId == request.ProductId);
                updateItem.SelectProduct = request.SelectProduct;
                await repository.UpadateAsync(updateItem);
            }
            return new GenericResponse<UpdateBasketDto> (ResponseType.Success, "Başarıyla güncellenmiştir");
        }
    }
}
