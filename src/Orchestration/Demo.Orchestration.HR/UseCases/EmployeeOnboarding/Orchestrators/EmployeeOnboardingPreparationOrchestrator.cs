using Azure.Messaging.ServiceBus;
using DataArc.Orchestrator;

using Demo.Infrastructure.HR.Messaging;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput;

namespace Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Orchestrators
{
    public class EmployeeOnboardingPreparationOrchestrator : Orchestrator<EmployeeOnboardingPreparationInput, EmployeeOnboardingPreparationOutput>
    {
        private readonly ServiceBusSender _sender;
        private readonly HROrchestrationRequestReply _requestReply;

        public EmployeeOnboardingPreparationOrchestrator(
            ServiceBusSender sender,
            HROrchestrationRequestReply requestReply)
        {
            _sender = sender;
            _requestReply = requestReply;
        }

        public override async Task<EmployeeOnboardingPreparationOutput> ExecuteAsync(
            EmployeeOnboardingPreparationInput input,
            EmployeeOnboardingPreparationOutput output)
        {
            var identityOutput = await _requestReply.RequestAsync<EmployeeOnboardingPreparationOutput>(_sender, input);

            output.UserExists = identityOutput.UserExists;
            output.UserId = identityOutput.UserId;
            output.UserName = identityOutput.UserName;
            output.EmailAddress = identityOutput.EmailAddress;

            return output;
        }
    }

    //public sealed class PrepareEmployeeOnboardingOrchestrator
    // : Orchestrator<PrepareEmployeeOnboardingInput, PrepareEmployeeOnboardingOutput>
    //{
    //    private readonly HRServiceBusClient _hRServiceBusClient;
    //    public PrepareEmployeeOnboardingOrchestrator(HRServiceBusClient serviceBusClient)
    //    {
    //        _hRServiceBusClient = serviceBusClient;
    //    }

    //    private readonly ILogger<PrepareEmployeeOnboardingOrchestrator> _logger;
    //    private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;
    //    private readonly IDbContextFactory<HrDbContext> _hrDbContextFactory;
    //    private readonly IDbContextFactory<FinanceDbContext> _financeDbContextFactory;
    //    private readonly IDbContextFactory<ItDbContext> _itDbContextFactory;
    //    private readonly IDbContextFactory<OperationsDbContext> _operationsDbContextFactory;

    //    public PrepareEmployeeOnboardingOrchestrator(
    //        IDbContextFactory<AuthDbContext> authDbContextFactory,
    //        IDbContextFactory<HrDbContext> hrDbContextFactory,
    //        IDbContextFactory<FinanceDbContext> financeDbContextFactory,
    //        IDbContextFactory<ItDbContext> itDbContextFactory,
    //        IDbContextFactory<OperationsDbContext> operationsDbContextFactory,
    //        ILogger<PrepareEmployeeOnboardingOrchestrator> logger)
    //    {
    //        _authDbContextFactory = authDbContextFactory;
    //        _hrDbContextFactory = hrDbContextFactory;
    //        _financeDbContextFactory = financeDbContextFactory;
    //        _itDbContextFactory = itDbContextFactory;
    //        _operationsDbContextFactory = operationsDbContextFactory;
    //        _logger = logger;
    //    }

    //    public override async Task<PrepareEmployeeOnboardingOutput> ExecuteAsync(PrepareEmployeeOnboardingInput input, PrepareEmployeeOnboardingOutput output)
    //    {
    //        try
    //        {
    //            /*
    //             * Identity is the starting point for employee onboarding.
    //             *
    //             * The public workflow identifies the user by username rather
    //             * than exposing the internal Identity primary key.
    //             */
    //            await using var authDbContext =
    //                await _authDbContextFactory.CreateDbContextAsync();

    //            var normalizedUserName =
    //                input.UserName.Trim().ToUpperInvariant();

    //            var user = await authDbContext.Users
    //                .AsNoTracking()
    //                .Where(user =>
    //                    user.NormalizedUserName == normalizedUserName)
    //                .Select(user => new
    //                {
    //                    user.Id,
    //                    user.UserName,
    //                    user.Email
    //                })
    //                .FirstOrDefaultAsync();

    //            if (user == null)
    //            {
    //                output.UserExists = false;
    //                return output;
    //            }

    //            output.UserExists = true;
    //            output.UserId = user.Id;
    //            output.UserName = user.UserName;
    //            output.EmailAddress = user.Email;

    //            /*
    //             * Determine whether HR has already materialised an Employee
    //             * for the selected Identity user.
    //             *
    //             * From this point onward the resolved Identity UserId is used
    //             * internally for relational persistence.
    //             */
    //            await using var hrDbContext =
    //                await _hrDbContextFactory.CreateDbContextAsync();

    //            var employee = await hrDbContext.Employee!
    //                .AsNoTracking()
    //                .Where(employee =>
    //                    employee.UserId == user.Id)
    //                .Select(employee => new
    //                {
    //                    employee.Id,
    //                    employee.OnBoardingStatus,
    //                    employee.IsArchived
    //                })
    //                .FirstOrDefaultAsync();

    //            /*
    //             * No Employee is the normal starting state for a new
    //             * onboarding request.
    //             */
    //            if (employee == null)
    //            {
    //                output.EmployeeExists = false;
    //                return output;
    //            }

    //            output.EmployeeExists = true;
    //            output.EmployeeId = employee.Id;
    //            output.OnBoardingStatus = employee.OnBoardingStatus;
    //            output.IsArchived = employee.IsArchived;

    //            /*
    //             * An Employee already exists, so gather the current
    //             * onboarding state across the remaining persistence
    //             * boundaries for policy evaluation.
    //             */
    //            await using var financeDbContext =
    //                await _financeDbContextFactory.CreateDbContextAsync();

    //            await using var itDbContext =
    //                await _itDbContextFactory.CreateDbContextAsync();

    //            await using var operationsDbContext =
    //                await _operationsDbContextFactory.CreateDbContextAsync();

    //            var hasDepartmentTask =
    //                hrDbContext.EmployeeDepartment!
    //                    .AsNoTracking()
    //                    .AnyAsync(employeeDepartment =>
    //                        employeeDepartment.EmployeeId == employee.Id);

    //            var payrollRecordExistsTask =
    //                financeDbContext.PayrollRecord!
    //                    .AsNoTracking()
    //                    .AnyAsync(payrollRecord =>
    //                        payrollRecord.EmployeeId == employee.Id);

    //            var accessRequestExistsTask =
    //                itDbContext.AccessRequest!
    //                    .AsNoTracking()
    //                    .AnyAsync(accessRequest =>
    //                        accessRequest.EmployeeId == employee.Id);

    //            var onboardingTaskExistsTask =
    //                operationsDbContext.OnboardingTask!
    //                    .AsNoTracking()
    //                    .AnyAsync(onboardingTask =>
    //                        onboardingTask.EmployeeId == employee.Id);

    //            await Task.WhenAll(
    //                hasDepartmentTask,
    //                payrollRecordExistsTask,
    //                accessRequestExistsTask,
    //                onboardingTaskExistsTask);

    //            output.HasDepartment =
    //                await hasDepartmentTask;

    //            output.PayrollRecordExists =
    //                await payrollRecordExistsTask;

    //            output.AccessRequestExists =
    //                await accessRequestExistsTask;

    //            output.OnboardingTaskExists =
    //                await onboardingTaskExistsTask;

    //            return output;
    //        }
    //        catch (OperationCanceledException)
    //        {
    //            throw;
    //        }
    //        catch (Exception exception)
    //        {
    //            _logger.LogError(
    //                exception,
    //                "Failed to prepare employee onboarding for user {UserName}.",
    //                input.UserName);

    //            throw;

    //            throw new NotImplementedException();
    //        }
    //    }
    //}

    //public sealed class PrepareEmployeeOnboardingOrchestrator
    // : Orchestrator<PrepareEmployeeOnboardingInput, PrepareEmployeeOnboardingOutput>
    //{
    //    private readonly HRServiceBusClient _hRServiceBusClient;
    //    public PrepareEmployeeOnboardingOrchestrator(HRServiceBusClient serviceBusClient)
    //    {
    //        _hRServiceBusClient = serviceBusClient;
    //    }

    //    public override async Task<PrepareEmployeeOnboardingOutput> ExecuteAsync(PrepareEmployeeOnboardingInput input, PrepareEmployeeOnboardingOutput output)
    //    {
    //        try
    //        {
    //            await _hRServiceBusClient.CreateSubscriptionAsync(
    //              input.EmployeeOnboardingMessage.TopicName,
    //              input.EmployeeOnboardingMessage.SubScriptionName,
    //              CancellationToken.None);//cts.Token); -- TODO: Addd cancelation tokens to all core libs

    //            // Messaging.
    //            await using var messagingClient =
    //                new ServiceBusClient(
    //                    messagingConnectionString,
    //                    new ServiceBusClientOptions
    //                    {
    //                        EnableCrossEntityTransactions = true
    //                    });

    //            await using var sender =
    //                messagingClient.CreateSender(input.EmployeeOnboardingMessage.TopicName);

    //            await using var receiver =
    //                messagingClient.CreateReceiver(
    //                    input.EmployeeOnboardingMessage.TopicName,
    //                    input.EmployeeOnboardingMessage.SubScriptionName);

    //            // Publish.
    //            var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(input.EmployeeOnboardingMessageData))
    //            {
    //                MessageId = Guid.NewGuid().ToString(),
    //                CorrelationId = Guid.NewGuid().ToString(),
    //                ContentType = "application/json",
    //                Subject = "PrepareEmployeeOnboarding"
    //            };

    //            await sender.SendMessageAsync(message, cts.Token);

    //            Console.WriteLine(
    //                $"Message published: {message.MessageId}");

    //            // Receive.
    //            var receivedMessage = await receiver.ReceiveMessageAsync(
    //                TimeSpan.FromSeconds(15),
    //                CancellationToken.None);
    //                //cts.Token);//cts.Token); -- TODO: Addd cancelation tokens to all core libs

    //            if (receivedMessage is null)
    //                throw new TimeoutException("No message received.");

    //            if (receivedMessage.MessageId != message.MessageId)
    //                throw new InvalidOperationException(
    //                    "Unexpected message received.");

    //            Console.WriteLine(
    //                $"Message received: {receivedMessage.Body}");

    //            // Acknowledge.
    //            await receiver.CompleteMessageAsync(
    //                receivedMessage,
    //                CancellationToken.None);
    //                //cts.Token);//cts.Token); -- TODO: Addd cancelation tokens to all core libs

    //            Console.WriteLine("Message acknowledged successfully.");
    //            Console.WriteLine("Completed successfully.");

    //        }
    //        catch
    //        {
    //            throw;
    //        }
    //    }
}
//}