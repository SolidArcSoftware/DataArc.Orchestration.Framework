using Microsoft.Extensions.Azure;

using Demo.Modules.Identity;
using Demo.WebApi.Identity.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// OpenAPI
builder.Services.AddOpenApi();

// Auth Module
builder.Services.AddIdentityModule(builder.Configuration);

// Azure Service Bus
builder.AddAzureServiceBusClient(
    "messaging",
    configureClientBuilder: clientBuilder =>
        clientBuilder.ConfigureOptions(options =>
        {
            options.EnableCrossEntityTransactions = true;
        }));

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapAuthEndpoints();
await app.RunAsync();