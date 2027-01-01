using System.Globalization;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.CreationFailureTestCases;
using YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures;

[Collection(EmulatorTestCollection1.CollectionName)]
public class ConsumerScopeFailuresTests
{
    private const string Feature = "scope-failures";
    private const string CreationFeature = "scope-creation-failures";
    private const string MessageSenderLogger = "MessageSender";

    private static readonly TimeSpan SettlementTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(200);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public ConsumerScopeFailuresTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    public static IEnumerable<object[]> CreationFailureTestCases =>
        CreationFailureTestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task ConsumerScopeFailures_ShouldLogEachFailureOnce(IConsumerScopeFailuresTestCase testCase)
    {
        ConsumerScopeFailuresTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    [Theory]
    [MemberData(nameof(CreationFailureTestCases))]
    public async Task ConsumerScopeFailures_ShouldLogScopeCreationFailures(IScopeCreationFailuresTestCase testCase)
    {
        ConsumerScopeFailuresTestResult result = await RunDuringHostDisposalAsync(
            testCase,
            TestContext.Current.CancellationToken
        );

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<ConsumerScopeFailuresTestResult> RunAsync(
        IConsumerScopeFailuresTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = scope.GetQueueName(testCase.QueueLogicalName);
        DeliveryRecorder<OrderPlaced> recorder = new();
        using (IHost host = BuildHost(
                   testCase.QueueLogicalName,
                   testCase.MaxDeliveryCount,
                   scope,
                   queueName,
                   services => AddConsumerServices(services, testCase, recorder),
                   queue => queue.AddConsumer<FailingDependencyConsumer>()
               ))
        {
            await host.StartAsync(cancellationToken);
            await host.Services.GetRequiredService<IMessageSender<OrderPlaced>>()
                .SendAsync(testCase.Message, cancellationToken);
            await recorder.WaitForDeliveriesAsync(testCase.DeliveriesToWaitFor, SettlementTimeout, cancellationToken);
            await WaitForDeadLetteredMessagesAsync(
                scope,
                queueName,
                testCase.DeadLetteredMessagesToWaitFor,
                cancellationToken
            );
            await host.StopAsync(cancellationToken);
        }

        return await BuildResultAsync(testCase.TestCaseId, scope, queueName, recorder, cancellationToken);
    }

    private async Task<ConsumerScopeFailuresTestResult> RunDuringHostDisposalAsync(
        IScopeCreationFailuresTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, CreationFeature, testCase.TestCaseId);
        string queueName = scope.GetQueueName(testCase.QueueLogicalName);
        DeliveryRecorder<OrderPlaced> recorder = new();
        DisposalGate disposalGate = new();
        IHost host = BuildHost(
            testCase.QueueLogicalName,
            testCase.MaxDeliveryCount,
            scope,
            queueName,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddSingleton(ConsumerFailurePlan.Never);
                services.AddSingleton<DisposalGate>(_ => disposalGate);
            },
            queue => queue.AddConsumer<FailingConsumer>()
        );
        await host.StartAsync(cancellationToken);
        host.Services.GetRequiredService<DisposalGate>();
        Task disposeTask = ((IAsyncDisposable)host).DisposeAsync().AsTask();
        try
        {
            await disposalGate.WaitForDisposalAsync(SettlementTimeout, cancellationToken);
            await SendFromOutsideHostAsync(testCase, scope, queueName, cancellationToken);
            await WaitForDeadLetteredMessagesAsync(
                scope,
                queueName,
                testCase.DeadLetteredMessagesToWaitFor,
                cancellationToken
            );
        }
        finally
        {
            disposalGate.Open();
            await disposeTask;
        }

        return await BuildResultAsync(testCase.TestCaseId, scope, queueName, recorder, cancellationToken);
    }

    private static async Task SendFromOutsideHostAsync(
        IScopeCreationFailuresTestCase testCase,
        TestCaseScope scope,
        string queueName,
        CancellationToken cancellationToken
    )
    {
        ServiceBusMessage message = new(BinaryData.FromObjectAsJson(testCase.Message))
        {
            MessageId = testCase.MessageId
        };
        await scope.Inspector.SendToQueueAsync(queueName, message, cancellationToken);
    }

    private static async Task<ConsumerScopeFailuresTestResult> BuildResultAsync(
        int testCaseId,
        TestCaseScope scope,
        string queueName,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        return new ConsumerScopeFailuresTestResult(
            testCaseId,
            recorder.GetDeliveries().Select(delivery => delivery.Context.DeliveryCount).ToList(),
            await scope.Inspector.PeekQueueAsync(queueName, cancellationToken),
            await scope.Inspector.PeekQueueDeadLetterAsync(queueName, cancellationToken),
            scope.Logs.GetLogsWithScopes().Where(log => log.Logger != MessageSenderLogger).ToList()
        );
    }

    private static void AddConsumerServices(
        IServiceCollection services,
        IConsumerScopeFailuresTestCase testCase,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        services.AddSingleton(recorder);
        services.AddSingleton(testCase.FailurePlan);
        services.AddScoped<FailingConsumer>();
        testCase.ConfigureServices(services);
    }

    private static IHost BuildHost(
        string queueLogicalName,
        int maxDeliveryCount,
        TestCaseScope scope,
        string queueName,
        Action<IServiceCollection> configureServices,
        Action<QueueBuilder<OrderPlaced>> addConsumer
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                configureServices(services);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Configure(scope.ConfigureNamespace);
                        builder.AddQueue<OrderPlaced>(
                            queueLogicalName,
                            queue =>
                            {
                                queue.Options.Configure(
                                    options =>
                                    {
                                        options.QueueName = queueName;
                                        options.CreateOnStartup = true;
                                        options.FailStartupOnProvisioningError = true;
                                        options.MaxDeliveryCount = maxDeliveryCount;
                                    }
                                );
                                addConsumer(queue);
                            }
                        );
                    }
                );
            }
        );
    }

    private static async Task WaitForDeadLetteredMessagesAsync(
        TestCaseScope scope,
        string queueName,
        int expectedCount,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource timeoutSource = new(SettlementTimeout);
        while (!timeoutSource.IsCancellationRequested)
        {
            List<DeadLetteredMessageDto> deadLetteredMessages = await scope.Inspector.PeekQueueDeadLetterAsync(
                queueName,
                cancellationToken
            );
            if (deadLetteredMessages.Count >= expectedCount)
            {
                return;
            }

            await Task.Delay(PollInterval, cancellationToken);
        }
    }
}

internal record ConsumerScopeFailuresTestResult(
    int TestCaseId,
    List<int> DeliveryCounts,
    List<PeekedMessageDto> RemainingMessages,
    List<DeadLetteredMessageDto> DeadLetteredMessages,
    List<CapturedScopedLogDto> Logs
);
