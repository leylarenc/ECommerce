using Application.Admin.CQRS.Dto;
using Application.Admin.CQRS.Request.AdminUser;
using ECommerce.AdminPanel.API.GenericController;
using ECommerce.AdminPanel.API.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.AdminPanel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class AdminUserController(IMediator mediator) : GenericControllerBase
    {

        [HttpPost("[action]")]
        public async Task<IActionResult> CreateAdminUser(CreateAdminUserRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateAdminUser(UpdateAdminUserByIdRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> AdminUserLogin(AdminUserLoginRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }
    }
}
