using Microsoft.AspNetCore.Http;
using MyperSoftware.Application.Interfaces;
using System;
using System.Net;
using System.Threading.Tasks;

namespace MyperSoftware.Web.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ILogService logService)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await logService.Error(
                    mensaje: "Error no controlado",
                    detalle: ex.ToString(),
                    origen: "Middleware"
                );

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsync("Ocurrió un error inesperado.");
            }
        }
    }
}
