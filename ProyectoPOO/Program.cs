using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Database;
using ProyectoPOO.Services.Categorias;
using ProyectoPOO.Services.Ciudadanos;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddControllers();


// Configuracion de la conexion a SQLite.
builder.Services.AddDbContext<ReportesDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("ReportesConnection")));

// Registro del servicio de Categoria.
builder.Services.AddTransient<ICategoriaService, CategoriaService>();
builder.Services.AddTransient<ICiudadanoService, CiudadanoService>();

var app = builder.Build();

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

