using Application.Customer.CQRS.Request;
using Application.Customer.CQRS.Request.CustomerAddress;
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
    public class RegionController(IMediator mediator) : GenericControllerBase
    {

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllCities()
        {
            var result = await mediator.Send(new GetCityRequest());

            return Response(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetCityTowns(int id)
        {
            var result = await mediator.Send(new GetTownRequest(id));

            return Response(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> CreateCustomerUserAddress(CreateCustomerUserAddressRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllCustomerUserAddress()
        {
            var result = await mediator.Send(new GetAllCustomerUserAddressRequest());

            return Response(result);
        }
    }
}
