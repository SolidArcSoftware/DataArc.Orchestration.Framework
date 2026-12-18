using Demo.Host.Aspire.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Aspire service discovery, health checks, telemetry and resilience.
builder.AddServiceDefaults();

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddOutputCache();

builder.Services.AddHttpClient("IdentityApi", client =>
{
    client.BaseAddress = new Uri("https+http://identity-api");
});

builder.Services.AddHttpClient("HRApi", client =>
{
    client.BaseAddress = new Uri("https+http://hr-api");
});

builder.Services.AddHttpClient("FinanceApi", client =>
{
    client.BaseAddress = new Uri("https+http://finance-api");
});

builder.Services.AddHttpClient("ITApi", client =>
{
    client.BaseAddress = new Uri("https+http://it-api");
});

builder.Services.AddHttpClient("OperationsApi", client =>
{
    client.BaseAddress = new Uri("https+http://operations-api");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();