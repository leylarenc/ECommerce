using Application.Commons.Interfaces;
using ECommerce.AdminPanel.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Persistance.Context;
using Persistance.Repositories;
using Persistance.Services;
using Persistance.Token;
using TokenHandler = Persistance.Token.TokenHandler;

namespace Persistance
{
    public static class ServiceRegistration
    {
        public static void AddPersistenceServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped<IToken, TokenHandler>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddDbContext<PostgreContext>(opt =>
            {
                var postgresqlConnectionUrl = configuration["AppSettings:PostgreConnection"];
                opt.UseNpgsql(postgresqlConnectionUrl);
            });

            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


        }

        public static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        }
    }
}
