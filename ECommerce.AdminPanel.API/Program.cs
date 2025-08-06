using Persistance;
using Application;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Commons.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ECommerce.AdminPanel.API.Services;
using ECommerce.AdminPanel.API.ExtentionsMiddleware;
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddApplicationService();
builder.Services.AddHttpContextAccessor();

//JWT paketi. Bu, buraya bir token gelirse addjwtbearer ile jwt token olduğunu bilir ve tokenvalidationparameters içindekilerle doğrulama gerçekleştirilir
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateAudience = true, //oluşturalacak token değerini kimlerin hangi sitelerin kullanacağını belirlediğimiz değerdir -> www.bilmemne.com
            ValidateIssuer = true, //oluşturulacak token değerinin kimin dağıttığını ifade edeceğimiz alandır -> www.myapi.com
            ValidateLifetime = true, // oluşturulan token değerinin süresini kontrol edecek olan doğrulamadır.
            ValidateIssuerSigningKey = true, //üretilecek token değerinin uygulamamıza ait bir değer olduğunu ifade eden suciry key verisinin doğrılamasıdır.
            ValidAudience = builder.Configuration["Token:Audience"],// appsettings.jsona yazılır
            ValidIssuer = builder.Configuration["Token:Issuer"],//appsettings.jsona yazılır
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"]))
        };
    });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(option =>
{
    option.SupportNonNullableReferenceTypes();
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerceAdminJwtAppAPI", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.ConfigureCustomMiddleware();

app.UseStaticFiles();

app.Run(); //asla bunun altına yazma

