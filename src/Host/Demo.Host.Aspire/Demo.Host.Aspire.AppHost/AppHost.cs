var builder = DistributedApplication.CreateBuilder(args);

// Azure Service Bus
var serviceBus = builder
    .AddAzureServiceBus("messaging")
    .RunAsEmulator();

// Topics and subscriptions
var userResolutionRequestedTopic = serviceBus
    .AddServiceBusTopic("user-resolution-requested");

userResolutionRequestedTopic.AddServiceBusSubscription("identity");

// Response queue
serviceBus.AddServiceBusQueue("employee-onboarding-response");

//var employeeCreatedTopic = serviceBus
//    .AddServiceBusTopic("employee-oboarded");

//employeeCreatedTopic.AddServiceBusSubscription("finance");
//employeeCreatedTopic.AddServiceBusSubscription("it");
//employeeCreatedTopic.AddServiceBusSubscription("operations");

// Identity
var identity = builder
    .AddProject<Projects.Demo_WebApi_Identity>("identity-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Finance
var finance = builder
    .AddProject<Projects.Demo_WebApi_Finance>("finance-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// HR
var hr = builder
    .AddProject<Projects.Demo_WebApi_HR>("hr-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// IT
var it = builder
    .AddProject<Projects.Demo_WebApi_IT>("it-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Operations
var operations = builder
    .AddProject<Projects.Demo_WebApi_Operations>("operations-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus);

// Web frontend
builder.AddProject<Projects.Demo_Host_Aspire_Web>("webfrontend")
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