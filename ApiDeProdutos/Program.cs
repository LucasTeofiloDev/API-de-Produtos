using ApiDeProdutos.Configurations;
using ApiDeProdutos.Repository.Implementations;
using ApiDeProdutos.Repository.Interfaces;
using V1ServiceInterface = ApiDeProdutos.Services.Interfaces.v1.IProductServices;
using V1Service = ApiDeProdutos.Services.Implementations.v1.ProductServices;
using V2Service = ApiDeProdutos.Services.Implementations.v2.ProductServices;
using V2ServiceInterface = ApiDeProdutos.Services.Interfaces.v2.IProductServices;
using System.Numerics;
using V1Converter = ApiDeProdutos.Data.Convert.Implementations.v1.ProductConverter;
using V2Converter = ApiDeProdutos.Data.Convert.Implementations.v2.ProductConverter;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.AddSerilogConfig(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddDatabaseConfig(builder.Configuration);
builder.Services.AddScoped<V1ServiceInterface, V1Service>();
builder.Services.AddScoped<V2ServiceInterface, V2Service>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<V1Converter>();
builder.Services.AddScoped<V2Converter>();
builder.Services.ConfigureEvolve(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
