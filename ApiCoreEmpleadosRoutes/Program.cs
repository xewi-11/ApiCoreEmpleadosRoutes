using ApiCoreEmpleadosRoutes.Data;
using ApiCoreEmpleadosRoutes.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddTransient<RepositoryEmpleados>();
builder.Services.AddDbContext<EmpleadosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlAzure")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}
app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();

//redirigir a la ruta de scalar
app.MapGet("/", () => Results.Redirect("/scalar"));

app.UseAuthorization();

app.MapControllers();

app.Run();
