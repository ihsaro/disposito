using Disposito.Web;
using Disposito.Web.Authentication;
using Disposito.Web.Components;
using Disposito.Web.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterWebDependencies(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/500", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/error/{0}", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseMiddleware<SessionExpiredMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapMediaEndpoints();
app.MapRazorComponents<App>();
app.MapSessionEndpoints();

app.Run();
