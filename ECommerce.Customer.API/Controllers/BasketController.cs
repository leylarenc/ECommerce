using Application.Customer.CQRS.Request.CustomerBasket;
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using Application.Customer.CQRS.Request.CustomerUser;
using ECommerce.Customer.API.GenericController;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Customer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BasketController (IMediator mediator) : GenericControllerBase
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddToBasket(AddToBasketRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetCustomerBasket()
        {
            var result = await mediator.Send(new GetCustomerBasketRequest());

            if (result == null) return NotFound();

            return Response(result);

        }

        [HttpGet("[action]")]
        public async Task<IActionResult> UpdateBasket([FromQuery] bool select, [FromQuery] int id)
        {
            var result = await mediator.Send(new UpdateBasketRequest(select,id));

            if (result == null) return NotFound();

            return Response(result);

        }

        [HttpGet("[action]")]
        public async Task<IActionResult> RemoveProductBasket([FromQuery] int id)
        {
            var result = await mediator.Send(new RemoveProductFromBasketRequest(id));

            if (result == null) return NotFound();

            return Response(result);

        }
    }
}
