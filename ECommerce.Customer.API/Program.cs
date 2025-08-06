using Persistance;
using Application;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Commons.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ECommerce.Customer.API.ExtentionMiddleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddApplicationService();
builder.Services.AddHttpContextAccessor();

//JWT paketi. Bu, buraya bir token gelirse addjwtbearer ile jwt token oldu?unu bilir ve tokenvalidationparameters içindekilerle do?rulama gerçekle?tirilir
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateAudience = true, //olu?turalacak token de?erini kimlerin hangi sitelerin kullanaca??n? belirledi?imiz de?erdir -> www.bilmemne.com
            ValidateIssuer = true, //olu?turulacak token de?erinin kimin da??tt???n? ifade edece?imiz aland?r -> www.myapi.com
            ValidateLifetime = true, // olu?turulan token de?erinin süresini kontrol edecek olan do?rulamad?r.
            ValidateIssuerSigningKey = true, //üretilecek token de?erinin uygulamam?za ait bir de?er oldu?unu ifade eden suciry key verisinin do?r?lamas?d?r.
            ValidAudience = builder.Configuration["Token:Audience"],// appsettings.jsona yaz?l?r
            ValidIssuer = builder.Configuration["Token:Issuer"],//appsettings.jsona yaz?l?r
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"]))
        };
    });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerceCustomerJwtAppAPI", Version = "v1" });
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
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseAuthentication();

app.ConfigureCustomMiddleware();

app.Run(); //asla bunun alt?na yazma

