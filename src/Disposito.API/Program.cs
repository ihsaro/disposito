using Disposito.API.Routes;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapAuthenticationEndpoints().MapEventsEndpoints().MapItemsEndpoints().MapUsersEndpoints();

app.Run();
