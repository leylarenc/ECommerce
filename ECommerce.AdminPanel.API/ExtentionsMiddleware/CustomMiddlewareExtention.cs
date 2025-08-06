using ECommerce.AdminPanel.API.Middlewares;

namespace ECommerce.AdminPanel.API.ExtentionsMiddleware
{
    public static class CustomMiddlewareExtention
    {
        public static void ConfigureCustomMiddleware(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
