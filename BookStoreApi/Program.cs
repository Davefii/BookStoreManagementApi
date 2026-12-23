using ApplicationLayer;
using BookStoreApi.Middleware;
using InfrastructureLayer;
using InfrastructureLayer.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructureLayer(
    builder.Configuration.GetConnectionString("BookStoreDZ")!);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();

var app = builder.Build();

app.UseExceptionHandler();
// Configure the HTTP request pipeline.
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "BookStore API v1");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/test-db", async (ApplicationLayer.Interfaces.IAppDbContext db) =>
    await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
        .CountAsync(db.Wilayas));

app.Run();
