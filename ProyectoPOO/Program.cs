using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Constants;
using ProyectoPOO.Database;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Middleware;
using ProyectoPOO.Services.Categorias;
using ProyectoPOO.Services.Ciudadanos;
using ProyectoPOO.Services.Reportes;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddControllers();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false)));

// Configurar las respuestas de errores de validacion.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
        new BadRequestObjectResult(new ResponseDto<object>
        {
            StatusCode = HttpStatusCodeConstant.BAD_REQUEST,

            Status = false,

            Message = "Datos inválidos",

            Data = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(e => e.ErrorMessage)
                        .ToArray())
        });
});


// Configuracion de la conexion a SQLite.
builder.Services.AddDbContext<ReportesDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("ReportesConnection")));

// Registro del servicio de Categoria.
builder.Services.AddTransient<ICategoriaService, CategoriaService>();
builder.Services.AddTransient<ICiudadanoService, CiudadanoService>();
builder.Services.AddTransient<IReporteService, ReporteService>();

var app = builder.Build();

// Registrar el middleware global de excepciones.
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.UseHttpsRedirection();

app.UseAuthorization();

app.Run();

