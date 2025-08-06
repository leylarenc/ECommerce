using Application.Admin.CQRS.Request.AdminBrand;
using Application.Admin.CQRS.Request.AdminCategory;
using Application.Admin.CQRS.Request.AdminItem;
using Application.Admin.CQRS.Request.AdminProduct;
using Application.Customer.CQRS.Request.CustomerUser;
using ECommerce.AdminPanel.API.GenericController;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.AdminPanel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ItemController(IMediator mediator) : GenericControllerBase
    {

        //KATEGORİ

        [HttpPost("[action]")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }

        [HttpGet("categories/tree")]
        public async Task<IActionResult> GetCategoryTree()
        {
            var tree = await mediator.Send(new GetAllCategoriesRequest());
            return Ok(tree);
        }


        //MARKA
        [HttpPost("[action]")]
        public async Task<IActionResult> CreateBrand(CreateBrandRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }
      
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllBrands()
        {
            var result = await mediator.Send(new GetAllBrandRequest());

            return Response(result);
        }

        //ÜRÜN
        [HttpPost("[action]")]
        public async Task<IActionResult> CreateProduct(CreateProductRequest request)
        {
            var result = await mediator.Send(request);

            return Response(result);
        }
    }
}
