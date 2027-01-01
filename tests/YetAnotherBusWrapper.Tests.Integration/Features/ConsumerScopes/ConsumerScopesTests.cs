using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes;

[Collection(EmulatorTestCollection6.CollectionName)]
public class ConsumerScopesTests
{
    private const string Feature = "consumer-scopes";
    private const string MessageSenderLogger = "MessageSender";

    private static readonly TimeSpan SettlementTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(200);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public ConsumerScopesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task ConsumerScopes_ShouldResolveConsumerInScopeOfEachMessage(IConsumerScopesTestCase testCase)
    {
        ConsumerScopesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<ConsumerScopesTestResult> RunAsync(
        IConsumerScopesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = scope.GetQueueName(testCase.QueueLogicalName);
        ScopeTracker tracker = new();
        using (IHost host = BuildHost(testCase, scope, queueName, tracker))
        {
            await host.StartAsync(cancellationToken);
            await SendAsync(host, testCase.Messages, cancellationToken);
            await WaitForSettlementAsync(testCase, scope, queueName, tracker, cancellationToken);
            await host.StopAsync(cancellationToken);
        }

        return new ConsumerScopesTestResult(
            testCase.TestCaseId,
            tracker.GetEvents(),
            await scope.Inspector.PeekQueueAsync(queueName, cancellationToken),
            await scope.Inspector.PeekQueueDeadLetterAsync(queueName, cancellationToken),
            scope.Logs.GetLogs().Where(log => log.Logger != MessageSenderLogger).ToList()
        );
    }

    private static IHost BuildHost(
        IConsumerScopesTestCase testCase,
        TestCaseScope scope,
        string queueName,
        ScopeTracker tracker
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(tracker);
                testCase.ConfigureServices(services);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Configure(scope.ConfigureNamespace);
                        builder.AddQueue<OrderPlaced>(
                            testCase.QueueLogicalName,
                            queue =>
                            {
                                queue.Options.Configure(
                                    options =>
                                    {
                                        options.QueueName = queueName;
                                        options.CreateOnStartup = true;
                                        options.FailStartupOnProvisioningError = true;
                                        options.MaxDeliveryCount = testCase.MaxDeliveryCount;
                                    }
                                );
                                queue.AddConsumer<ScopeTrackingConsumer>();
                            }
                        );
                    }
                );
            }
        );
    }

    private static async Task SendAsync(
        IHost host,
        IReadOnlyList<OrderPlaced> messages,
        CancellationToken cancellationToken
    )
    {
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        await sender.SendAsync(messages, cancellationToken);
    }

    private static async Task WaitForSettlementAsync(
        IConsumerScopesTestCase testCase,
        TestCaseScope scope,
        string queueName,
        ScopeTracker tracker,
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
            if (tracker.GetConsumedCount() >= testCase.ConsumedMessagesToWaitFor
                && deadLetteredMessages.Count >= testCase.DeadLetteredMessagesToWaitFor)
            {
                return;
            }

            await Task.Delay(PollInterval, cancellationToken);
        }
    }
}

internal record ConsumerScopesTestResult(
    int TestCaseId,
    List<ScopeEventDto> Events,
    List<PeekedMessageDto> RemainingMessages,
    List<DeadLetteredMessageDto> DeadLetteredMessages,
    List<CapturedLogDto> Logs
);
