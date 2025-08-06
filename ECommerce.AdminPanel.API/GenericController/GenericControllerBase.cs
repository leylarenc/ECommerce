using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.AdminPanel.API.GenericController
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenericControllerBase : ControllerBase
    {
        [NonAction]
        protected new IActionResult Response<T>(IResponseT<T>? response) 
        
        {
            if (response == null)
            {
                return NotFound(response);

            }
            else if (response.ResponseType == ResponseType.NotFound)
            {
                return NotFound(response);
            }
            else if (response.ResponseType == ResponseType.ValidationError)
            {
                return BadRequest(response);
            }
            else if (response.ResponseType == ResponseType.SystemError)
            {
                return BadRequest(response);
            }
            else
            {
                return Ok(response);
            }
        }
    }
}
