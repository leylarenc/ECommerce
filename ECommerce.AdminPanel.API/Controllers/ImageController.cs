using Application.Admin.CQRS.Request.AdminImage.BrandImage;
using Application.Admin.CQRS.Request.AdminImage.ProductImage;
using Application.Admin.CQRS.Request.AdminUser;
using ECommerce.AdminPanel.API.GenericController;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.AdminPanel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ImageController(IMediator mediator) : GenericControllerBase
    {

        [HttpPost("[action]")]
        public async Task<IActionResult> UploadBrandLogo([FromForm] UploadBrandLogoRequest request)
        {
            var result = await mediator.Send(request);
            return Response(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UploadProductImgage([FromForm] UploadProductImagesRequest request)
        {
            var result = await mediator.Send(request);
            return Response(result);
        }

    }
}
