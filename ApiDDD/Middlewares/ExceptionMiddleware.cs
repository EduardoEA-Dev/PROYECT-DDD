using Application.Base;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                await HandleValidationExceptionAsync(context, ex);
            }
            catch (Exception)
            {
                await HandleGeneralExceptionAsync(context);
            }
        }

        private static async Task HandleValidationExceptionAsync(HttpContext context, ValidationException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var response = new ResponseBase<object>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Errores de validación.",
                Data = ex.Errors.Select(x => new
                {
                    Campo = x.PropertyName,
                    Error = x.ErrorMessage
                }).ToList()
            };

            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);
        }

        private static async Task HandleGeneralExceptionAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ResponseBase<object>
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Message = "Ocurrió un error interno en el servidor.",
                Data = null
            };

            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);
        }
    }
}