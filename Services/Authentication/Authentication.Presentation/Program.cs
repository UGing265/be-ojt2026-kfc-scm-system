using Authentication.PresentationLayer.Extensions;
using PresentationLayer.Extensions;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Configuration.AddUserSecrets<Program>();

// business logic: repositories, services, unit of work
builder.Services.AddApplicationServices();

// third party services: database, caching, messaging, etc.
builder.Services.AddInfrastructureServices(config);

// presentation 
builder.Services.AddPresentationServices();

// swagger and auth
builder.Services.AddSwaggerAndAuth(config);

var app = builder.Build();

//app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
