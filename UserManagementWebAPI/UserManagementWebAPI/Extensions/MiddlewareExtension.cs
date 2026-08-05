using UserManagementWebAPI.DTO_s.AutoMapper;
using UserManagementWebAPI.Middleware;

namespace UserManagementWebAPI.Extensions
{
    public static class MiddlewareExtension
    {
        public static WebApplication MyMiddleware(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                
            }

            app.UseMiddleware<GlobalExceptionHandling>();
           

            app.UseHttpsRedirection();

            app.MapControllers();

            return app;
        }
    }
}
