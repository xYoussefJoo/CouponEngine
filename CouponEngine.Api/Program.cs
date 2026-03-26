using CouponEngine.Api.Middlewares;
using CouponEngine.Application.Interfaces;
using CouponEngine.Application.Services;
using CouponEngine.Infrastructure.Repositories;
using FluentValidation;
using CouponEngine.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the infrastructure and application services
builder.Services.AddSingleton<ICouponRepository, InMemoryCouponRepository>();
builder.Services.AddScoped<ICouponService, CouponService>();

// Register FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<ValidateCouponRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
