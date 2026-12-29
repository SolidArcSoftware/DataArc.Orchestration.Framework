var builder = DistributedApplication.CreateBuilder(args);

// Azure Service Bus
var serviceBus = builder
    .AddAzureServiceBus("messaging")
    .RunAsEmulator();

// Identity - User Resolution
var userResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("user-resolution-requested");

userResolutionRequestedTopic.AddServiceBusSubscription("identity");

// HR - Employee Resolution
var employeeResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("employee-resolution-requested");

employeeResolutionRequestedTopic.AddServiceBusSubscription("hr");

// Finance - Payroll Resolution
var payrollResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("payroll-resolution-requested");

payrollResolutionRequestedTopic.AddServiceBusSubscription("finance");

// IT - Access Resolution
var accessResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("access-resolution-requested");

accessResolutionRequestedTopic.AddServiceBusSubscription("it");

// Operations - Onboarding Task Resolution
var onboardingTaskResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("onboarding-task-resolution-requested");

onboardingTaskResolutionRequestedTopic.AddServiceBusSubscription("operations");

// HR - Response Queue
serviceBus.AddServiceBusQueue("employee-onboarding-response");

// Identity
var identity = builder
    .AddDotnetProject(
        "identity-api",
        "../../../Presentation/Apis/Demo.WebApi.Identity/Demo.WebApi.Identity.csproj")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Finance
var finance = builder
    .AddDotnetProject(
        "finance-api",
        "../../../Presentation/Apis/Demo.WebApi.Finance/Demo.WebApi.Finance.csproj")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// HR
var hr = builder
    .AddDotnetProject(
        "hr-api",
        "../../../Presentation/Apis/Demo.WebApi.HR/Demo.WebApi.HR.csproj")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// IT
var it = builder
    .AddDotnetProject(
        "it-api",
        "../../../Presentation/Apis/Demo.WebApi.IT/Demo.WebApi.IT.csproj")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Operations
var operations = builder
    .AddDotnetProject(
        "operations-api",
        "../../../Presentation/Apis/Demo.WebApi.Operations/Demo.WebApi.Operations.csproj")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Web frontend
builder
    .AddDotnetProject(
        "webfrontend",
        "../../../Presentation/Demo.Host.Aspire.Web/Demo.Host.Aspire.Web.csproj")
    .WithReference(identity)
    .WithReference(finance)
    .WithReference(hr)
    .WithReference(it)
    .WithReference(operations)
    .WaitFor(identity)
    .WaitFor(finance)
    .WaitFor(hr)
    .WaitFor(it)
    .WaitFor(operations);

builder.Build().Run();