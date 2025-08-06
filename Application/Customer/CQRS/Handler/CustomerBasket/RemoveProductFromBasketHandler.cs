
using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.CustomerBasket;
using Application.Customer.CQRS.Request.CustomerBasket;
using Domain.EfCoreModels;
using ECommerce.AdminPanel.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Application.Customer.CQRS.Handler.CustomerBasket
{
    public class RemoveProductFromBasketHandler(IRepository<Basket> repository,
        IToken token,
        IUserService userService) : IRequestHandler<RemoveProductFromBasketRequest, GenericResponse<RemoveProductFromBasketDto>>
    {
        public async Task<GenericResponse<RemoveProductFromBasketDto>> Handle(RemoveProductFromBasketRequest request, CancellationToken cancellationToken)
        {
            var userId = int.Parse(userService.GetUserId());


            var basketData = await repository
                .GetQuery()
                .Where(x => x.AccId == userId)
                .ToListAsync(cancellationToken);

            if (basketData == null)
            {
                return new GenericResponse<RemoveProductFromBasketDto>(Commons.Enums.ResponseType.NotFound, "Sepetinizde ürün bulunmamaktadır");
            }
            else
            {
                var removeData = basketData.FirstOrDefault(x => x.ProductId == request.ProductId);
                if (removeData == null)
                {
                    return new GenericResponse<RemoveProductFromBasketDto>(ResponseType.NotFound, "Ürün Bulunamadı");
                }
                await repository.SaveChangesAsync(removeData);
            }

            return new GenericResponse<RemoveProductFromBasketDto>(ResponseType.Success, "Ürün Sepetinizden Çıkarılmıştır");
        }
    }
}
