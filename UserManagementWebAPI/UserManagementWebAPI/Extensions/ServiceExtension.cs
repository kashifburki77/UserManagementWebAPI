using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using UserManagementWebAPI.Data;
using UserManagementWebAPI.DTO_s.AutoMapper;
using UserManagementWebAPI.Repositories.Implementation;
using UserManagementWebAPI.Repositories.Interfaces;
using UserManagementWebAPI.Services.Implementation;
using UserManagementWebAPI.Services.Interfaces;

namespace UserManagementWebAPI.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection MyService(this IServiceCollection service, ConfigurationManager manager)
        {
            service.AddScoped<IUserService, UserService>();
            service.AddEndpointsApiExplorer();
            service.AddDbContext<ApplicationDbContext>(option => option.UseSqlServer(manager.GetConnectionString("DefaultConnection")));
            service.AddControllers();
            service.AddSwaggerGen();
            service.AddAutoMapper(typeof(MyAutomapper));
            service.AddScoped<IPasswordEncrypter, PasswordEncrypter>();
                   

            return service;
        }

        public static IServiceCollection Myrepository(this IServiceCollection service)
        {
             service.AddScoped<IUserRepo, UserRepo>();

            return service;
        }


    }
}
