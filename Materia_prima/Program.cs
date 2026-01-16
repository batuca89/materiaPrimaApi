using Application.Mappings;
using Application.Services;      
using Application.Validators;
using Domain.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure;
using Infrastructure.Persistence;   
using Materia_prima.Common.Middleware;
using Microsoft.EntityFrameworkCore;
//using static Application.Validators.BaseAnalisisValidator<T>;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// servicios de aplicación
builder.Services.AddScoped<PuntoMuestreoService>();
builder.Services.AddScoped<AnalisisService>();

// validatores
//builder.Services.AddValidatorsFromAssemblyContaining<CreateAnalisisValidator>();
//builder.Services.AddFluentValidationAutoValidation();

//Configuración básica de Controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Llamas al registro de Mapster
MapsterConfig.RegisterMappings();

var app = builder.Build();

// Middleware de manejo global de excepciones
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
// Pipeline de HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();