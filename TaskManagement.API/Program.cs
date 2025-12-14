using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TaskManagement.API.Helpers;
using TaskManagement.API.Infrastructure.Data;
using TaskManagement.API.Infrastructure.Messaging;
using TaskManagement.API.Middleware;


var builder = WebApplication.CreateBuilder(args);


// Logging
Log.Logger = new LoggerConfiguration()
.WriteTo.File("Logs/app.log", rollingInterval: RollingInterval.Day)
.CreateLogger();
builder.Host.UseSerilog();


// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// RabbitMqPublisher
builder.Services.AddSingleton<RabbitMqPublisher>();


// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("A9f1K3mP0qT7!eX2W9zB6dL4rU8#vS1G5hN3yP0tV7qW2cF9jK1"))
    };
});
builder.Services.AddSingleton<JwtTokenGenerator>();


builder.Services.AddAuthorization();


var app = builder.Build();


app.UseMiddleware<ExceptionMiddleware>();


app.UseSwagger();
app.UseSwaggerUI();


app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.Run();