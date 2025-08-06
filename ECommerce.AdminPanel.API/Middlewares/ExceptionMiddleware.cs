using Application.Commons.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Security.Authentication;

namespace ECommerce.AdminPanel.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
            
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (AccessViolationException avEx)
            {
                await HandleExceptionAsync(httpContext, avEx);
            }
            catch (ArgumentNullException anEx)
            {
                await HandleExceptionAsync(httpContext, anEx);
            }
            catch (BadImageFormatException bifEx)
            {
                await HandleExceptionAsync(httpContext, bifEx);
            }
            catch (FileLoadException flEx)
            {
                await HandleExceptionAsync(httpContext, flEx);
            }
            catch (ValidationException vEx)
            {
                await HandleExceptionAsync(httpContext, vEx);
            }
            catch (NpgsqlException nsqlEx)
            {
                await HandleExceptionAsync(httpContext, nsqlEx);
            }
            catch (CookieException cEx)
            {
                await HandleExceptionAsync(httpContext, cEx);
            }
            catch (DllNotFoundException dEx)
            {
                await HandleExceptionAsync(httpContext, dEx);
            }
            catch (FieldAccessException faEx)
            {
                await HandleExceptionAsync(httpContext, faEx);
            }
            catch (FormatException fEx)
            {
                await HandleExceptionAsync(httpContext, fEx);
            }
            catch (HttpRequestException hrEx)
            {
                await HandleExceptionAsync(httpContext, hrEx);
            }
            catch (IndexOutOfRangeException iorEX)
            {
                await HandleExceptionAsync(httpContext, iorEX);
            }
            catch (InvalidDataException idEx)
            {
                await HandleExceptionAsync(httpContext, idEx);
            }
            catch (FileNotFoundException fnfEx)
            {
                await HandleExceptionAsync(httpContext, fnfEx);
            }
            catch (InvalidTimeZoneException itzEx)
            {
                await HandleExceptionAsync(httpContext, itzEx);
            }
            catch (IOException ioEx)
            {
                await HandleExceptionAsync(httpContext, ioEx);
            }
            catch (NullReferenceException nrEx)
            {
                await HandleExceptionAsync(httpContext, nrEx);
            }
            catch (OverflowException ofEx)
            {
                await HandleExceptionAsync(httpContext, ofEx);
            }
            catch (OutOfMemoryException ofmEx)
            {
                await HandleExceptionAsync(httpContext, ofmEx);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                await HandleExceptionAsync(httpContext, uaEx);
            }
            catch (StackOverflowException sofEx)
            {
                await HandleExceptionAsync(httpContext, sofEx);
            }
            catch (AuthenticationException aEx)
            {
                await HandleExceptionAsync(httpContext, aEx);
            }
            catch (DataException dEx)
            {
                await HandleExceptionAsync(httpContext, dEx);
            }
            catch (System.Text.Json.JsonException jEx)
            {
                await HandleExceptionAsync(httpContext, jEx);
            }
            catch (NotSupportedException nsEx)
            {
                await HandleExceptionAsync(httpContext, nsEx);
            }
            catch (InvalidOperationException iopEx)
            {
                await HandleExceptionAsync(httpContext, iopEx);
            }
            catch (DbException dbEx)
            {
                await HandleExceptionAsync(httpContext, dbEx);
            }
            catch (DbUpdateException dbEx)
            {
                await HandleExceptionAsync(httpContext, dbEx);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }

        }
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // bug
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var message = exception switch
            {
                AccessViolationException => "Access violation error from the custom middleware",
                ArgumentNullException => "Sistem Hatası 100",
                BadImageFormatException => "Sistem Hatası 200",
                FileLoadException => "Sistem Hatası 300",
                ValidationException => "Sistem Hatası 400",
                NpgsqlException => "Postgresql veritabanı hatası.",
                CookieException => "Sistem Hatası 600",
                DllNotFoundException => "Sistem Hatası 700",
                FieldAccessException => "Sistem Hatası 800",
                FormatException => "Sistem Hatası 900",
                HttpRequestException => "Sistem Hatası 1000",
                IndexOutOfRangeException => "Sistem Hatası 1100",
                InvalidDataException => "Sistem Hatası 1200",
                FileNotFoundException => "Sistem Hatası 1300",
                InvalidTimeZoneException => "Sistem Hatası 1400",
                IOException => "Sistem Hatası 1500",
                NullReferenceException => "Sistem Hatası 1600",
                OverflowException => "Sistem Hatası 1700",
                OutOfMemoryException => "Sistem Hatası 1800",
                UnauthorizedAccessException => "Sistem Hatası 1900",
                StackOverflowException => "Sistem Hatası 2000",
                AuthenticationException => "Sistem Hatası 2100",
                DataException => "Sistem Hatası 2200",
                System.Text.Json.JsonException => "Sistem Hatası 2300",
                NotSupportedException => "Sistem Hatası 2500",
                InvalidOperationException => "Sistem Hatası 2600",
                DbException => "Sistem Hatası 2700",
                DbUpdateException => "Sistem Hatası 2800.",
                Exception => "Sistem Hatası 9000." + exception.Message,
                _ => "Beklenmedik bir hata oluştu!"

            };


            await context.Response.WriteAsync(new ErrorDetails()
            {
                StatusCode = context.Response.StatusCode,
                Message = message,
            }.ToString());
        }
    }
}
