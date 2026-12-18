using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource(
            TimeSpan.FromMinutes(5));

        // Reference the existing AppHost.
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Demo_Host_Aspire_AppHost>(
                cts.Token);

        await using var app = await builder.BuildAsync(cts.Token);

        try
        {
            // Start the entire distributed application.
            await app.StartAsync(cts.Token);

            // Wait until the broker is ready.
            await app.ResourceNotifications
                .WaitForResourceHealthyAsync("messaging", cts.Token);

            Console.WriteLine("Service Bus is ready.");

            // Obtain the messaging connection string from Aspire.
            var messagingConnectionString =
                await app.GetConnectionStringAsync(
                    "messaging", cts.Token)
                ?? throw new InvalidOperationException(
                    "Service Bus connection string is missing.");

            // Obtain the allocated administration endpoint.
            var administrationEndpoint = app.GetEndpoint(
                "messaging",
                "emulatorhealth");

            string administrationConnectionString =
                $"Endpoint=sb://localhost:{administrationEndpoint.Port};" +
                "SharedAccessKeyName=RootManageSharedAccessKey;" +
                "SharedAccessKey=SAS_KEY_VALUE;" +
                "UseDevelopmentEmulator=true;";

            // Administration.
            var administrationClient =
                new ServiceBusAdministrationClient(
                    administrationConnectionString);

            // Isolate the POC from the real business consumers.
            const string topicName = "console-test";
            const string subscriptionName = "console-test";

            if (!(await administrationClient
                .TopicExistsAsync(topicName, cts.Token)).Value)
            {
                await administrationClient.CreateTopicAsync(
                    topicName,
                    cts.Token);

                Console.WriteLine($"Topic created: {topicName}");
            }

            if (!(await administrationClient
                .SubscriptionExistsAsync(
                    topicName,
                    subscriptionName,
                    cts.Token)).Value)
            {
                await administrationClient.CreateSubscriptionAsync(
                    topicName,
                    subscriptionName,
                    cts.Token);

                Console.WriteLine(
                    $"Subscription created: {subscriptionName}");
            }

            // Messaging.
            await using var messagingClient =
                new ServiceBusClient(
                    messagingConnectionString,
                    new ServiceBusClientOptions
                    {
                        EnableCrossEntityTransactions = true
                    });

            await using var sender =
                messagingClient.CreateSender(topicName);

            await using var receiver =
                messagingClient.CreateReceiver(
                    topicName,
                    subscriptionName);

            // Publish.
            var message = new ServiceBusMessage("Hello from SolidArc")
            {
                MessageId = Guid.NewGuid().ToString()
            };

            await sender.SendMessageAsync(message, cts.Token);

            Console.WriteLine(
                $"Message published: {message.MessageId}");

            // Receive.
            var receivedMessage = await receiver.ReceiveMessageAsync(
                TimeSpan.FromSeconds(15),
                cts.Token);

            if (receivedMessage is null)
                throw new TimeoutException("No message received.");

            if (receivedMessage.MessageId != message.MessageId)
                throw new InvalidOperationException(
                    "Unexpected message received.");

            Console.WriteLine(
                $"Message received: {receivedMessage.Body}");

            // Acknowledge.
            await receiver.CompleteMessageAsync(
                receivedMessage,
                cts.Token);

            Console.WriteLine("Message acknowledged successfully.");
            Console.WriteLine("POC completed successfully.");

            Console.ReadLine();
        }
        finally
        {
            await app.StopAsync();
        }
    }
}