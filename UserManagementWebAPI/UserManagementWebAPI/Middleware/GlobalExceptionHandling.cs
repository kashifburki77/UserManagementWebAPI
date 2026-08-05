using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace UserManagementWebAPI.Middleware
{
    public class GlobalExceptionHandling(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
               await _next(context);
            }

            catch (Exception ex)
            {
              await  HandlingException(context, ex);
            }
        }

        private async Task HandlingException(HttpContext context, Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            ProblemDetails problemdetail = new()
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = " Internal Server Error",
                Detail = "An Internal Server Error has Occurred, Please try again Later",
                Type = "http://httpstatuses.com/500",
                Instance = context.Request.Path,

            };

                await context.Response.WriteAsJsonAsync(problemdetail);
        }


    }
}
