using Disposito.API;
using Disposito.API.Filters;
using Disposito.API.Routes;
using Disposito.Application;
using Disposito.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder
    .Services.RegisterApiDependencies(builder.Configuration)
    .RegisterApplicationDependencies()
    .RegisterInfrastructureDependencies(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup(string.Empty)
    .AddEndpointFilterFactory(ValidationFilter.Create)
    .MapAuthenticationEndpoints()
    .MapEventsEndpoints()
    .MapItemsEndpoints()
    .MapSettingsEndpoints()
    .MapUsersEndpoints();

app.Run();
