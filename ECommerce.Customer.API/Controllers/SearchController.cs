using Application.Customer.CQRS.Request.CustomerAddress;
using Application.Customer.CQRS.Request.CustomerSmartSearch;
using Application.Customer.CQRS.Request.CustomerUser;
using Application.Customer.CQRS.Request.Images;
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
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SearchController(IMediator mediator) : GenericControllerBase
    {
        [HttpGet("[action]/{search}")]
        public async Task<IActionResult> GetSmartSearch(string search)
        {
            var result = await mediator.Send(new GetSmartSearchRequest(search));

            if (result == null) return NotFound();

            return Response(result);

        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetProductSearch([FromQuery] string? search, [FromQuery] int? id, [FromQuery] int page)
        {
            var result = await mediator.Send(new ProductSearchRequest(search, id, page));

            return Response(result);

        }

        [HttpGet("[action]/{imageName}")]
        public async Task<IActionResult> GetImage(string imageName)
        {
            var result = await mediator.Send(new GetImagesRequest(imageName));

            return File(result.Data.ImgUrl,"image/jpeg");

        }
    }
}
