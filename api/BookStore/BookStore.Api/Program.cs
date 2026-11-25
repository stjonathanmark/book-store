using BookStore.Application;
using BookStore.Infrastructure;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Logging;
using Serilog;
using Serilog.Context;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;

// Add services to the container.
services.AddSerilog(opts =>
{
    opts.ReadFrom.Configuration(config);
});


services.AddCors();

services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

services
    .AddBookStoreInfrastructure(config)
    .AddBookStoreApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    var headerName = "X-Correlation-Id";
    var correlationId = context.Request.Headers[headerName].FirstOrDefault();

    if (string.IsNullOrWhiteSpace(correlationId))
        correlationId = Guid.NewGuid().ToString();

    context.Response.OnStarting(() =>
    {
        context.Response.Headers[headerName] = correlationId;
        return Task.CompletedTask;
    });

    LogContext.PushProperty("CorrelationId", correlationId);

    await next(context);
});

app.UseSerilogRequestLogging();

app.MapControllers();

app.Run();
