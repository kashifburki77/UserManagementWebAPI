using Microsoft.EntityFrameworkCore;
using UserManagementWebAPI.Data;
using UserManagementWebAPI.Extensions;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.MyService(builder.Configuration);
builder.Services.Myrepository();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

// Configure the HTTP request pipeline.


app.MyMiddleware();
app.Run();
