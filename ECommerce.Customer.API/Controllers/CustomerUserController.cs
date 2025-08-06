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
    public class CustomerUserController (IMediator mediator) : GenericControllerBase
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> CreateCustomerUser(CreateCustomeruserRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }


        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetCustomerUser(int id)
        {
            var result = await mediator.Send(new GetCustomerByIdUserRequest(id));

            if (result == null) return NotFound();

            return Response(result);

        }


        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllCustomerUser()
        {
            var result = await mediator.Send(new GetCustomerUserRequest());

            return Response(result);
        }


        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateCustomerUser(UpdateCustomerUserByIdRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }


        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> DeleteCustomerUser(int id)
        {
            var result = await mediator.Send(new DeleteCustomerUserByIdRequest(id));

            return Response(result);
        }


        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> CustomerUserLogin(CustomerUserLoginRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }
    }
}
