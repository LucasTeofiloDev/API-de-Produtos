using ApiDeProdutos.Configurations;
using ApiDeProdutos.Data.Convert.Implementations;
using ApiDeProdutos.Repository.Implementations;
using ApiDeProdutos.Repository.Interfaces;
using ApiDeProdutos.Services.Implementations.v1;
using ApiDeProdutos.Services.Interfaces.v1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.AddSerilogConfig(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddDatabaseConfig(builder.Configuration);
builder.Services.AddScoped<IProductServices, ProductServices>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ProductConverter>();
builder.Services.ConfigureEvolve(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
