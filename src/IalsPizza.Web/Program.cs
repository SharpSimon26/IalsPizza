using IalsPizza.Application.Configuration;
using IalsPizza.Application.Interfaces.Notifications;
using IalsPizza.Infrastructure.Configuration;
using IalsPizza.Web.Components;
using IalsPizza.Web.Hubs;
using IalsPizza.Web.Notifications;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// SignalR
builder.Services.AddSignalR();
builder.Services.AddScoped<IOrderUpdateNotifier, SignalROrderUpdateNotifier>();

builder.Services.AddInfrastructure();
builder.Services.AddApplication();

var app = builder.Build();

// Hub updates ordini
app.MapHub<OrderUpdatesHub>("/hubs/order-updates");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
