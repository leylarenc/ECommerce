using ECommerce.Customer.API.Middlewares;

namespace ECommerce.Customer.API.ExtentionMiddleware
{
    public static class CustomMiddlewareExtention
    {
        public static void ConfigureCustomMiddleware(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
