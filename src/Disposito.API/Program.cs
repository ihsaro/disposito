using Disposito.API.Routes;
using Disposito.Application;
using Disposito.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder
    .Services.RegisterApplicationDependencies()
    .RegisterInfrastructureDependencies(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapAuthenticationEndpoints().MapEventsEndpoints().MapItemsEndpoints().MapUsersEndpoints();

app.Run();
