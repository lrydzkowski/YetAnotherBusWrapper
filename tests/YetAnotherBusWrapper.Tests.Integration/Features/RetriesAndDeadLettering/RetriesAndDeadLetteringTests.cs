using System.Globalization;
using System.Text;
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
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering;

[Collection(EmulatorTestCollection2.CollectionName)]
public class RetriesAndDeadLetteringTests
{
    private const string Feature = "retries";
    private const string JsonContentType = "application/json";
    private const string MessageSenderLogger = "MessageSender";

    private static readonly TimeSpan SettlementTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(200);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public RetriesAndDeadLetteringTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task RetriesAndDeadLettering_ShouldRedeliverFailedMessagesUntilMaxDeliveryCount(
        IRetriesAndDeadLetteringTestCase testCase
    )
    {
        RetriesAndDeadLetteringTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<RetriesAndDeadLetteringTestResult> RunAsync(
        IRetriesAndDeadLetteringTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string entityName = GetEntityName(testCase, scope);
        DeliveryRecorder<OrderPlaced> recorder = new();

        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, entityName, recorder);
            await host.StartAsync(cancellationToken);
            await SendMessagesAsync(host, testCase.Messages, cancellationToken);
            await SendRawMessagesAsync(scope, entityName, testCase.RawMessages, cancellationToken);
            await recorder.WaitForDeliveriesAsync(testCase.DeliveriesToWaitFor, SettlementTimeout, cancellationToken);
            await WaitForDeadLetteredMessagesAsync(scope, entityName, testCase, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<PeekedMessageDto> remainingMessages = await PeekRemainingMessagesAsync(
            scope,
            entityName,
            testCase,
            cancellationToken
        );
        List<DeadLetteredMessageDto> deadLetteredMessages = await PeekDeadLetteredMessagesAsync(
            scope,
            entityName,
            testCase,
            cancellationToken
        );

        return new RetriesAndDeadLetteringTestResult(
            testCase.TestCaseId,
            testCase.MaxDeliveryCount,
            testCase.FailurePlan,
            testCase.Messages,
            testCase.RawMessages,
            recorder.GetDeliveries(),
            remainingMessages,
            deadLetteredMessages,
            scope.Logs.GetLogsWithScopes().Where(log => log.Logger != MessageSenderLogger).ToList(),
            thrownException
        );
    }

    private static string GetEntityName(IRetriesAndDeadLetteringTestCase testCase, TestCaseScope scope)
    {
        return testCase.EntityKind == ConsumerEntityKind.Queue
            ? scope.GetQueueName(testCase.EntityLogicalName)
            : scope.GetTopicName(testCase.EntityLogicalName);
    }

    private static IHost BuildHost(
        IRetriesAndDeadLetteringTestCase testCase,
        TestCaseScope scope,
        string entityName,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddSingleton(testCase.FailurePlan);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Configure(scope.ConfigureNamespace);
                        AddEntityAndConsumer(builder, testCase, entityName);
                        testCase.ConfigureBus(builder);
                    }
                );
            }
        );
    }

    private static void AddEntityAndConsumer(
        YetAnotherBusWrapperBuilder builder,
        IRetriesAndDeadLetteringTestCase testCase,
        string entityName
    )
    {
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            AddQueueAndConsumer(builder, testCase, entityName);

            return;
        }

        AddTopicAndConsumer(builder, testCase, entityName);
    }

    private static void AddQueueAndConsumer(
        YetAnotherBusWrapperBuilder builder,
        IRetriesAndDeadLetteringTestCase testCase,
        string queueName
    )
    {
        builder.AddQueue<OrderPlaced>(
            testCase.EntityLogicalName,
            queue =>
            {
                if (testCase.ConfigureMessage is not null)
                {
                    queue.ConfigureMessage(testCase.ConfigureMessage);
                }

                queue.ConfigureCreateOptions(
                    options => options.LockDuration = testCase.LockDuration ?? options.LockDuration
                );
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = queueName;
                        options.MaxDeliveryCount = testCase.MaxDeliveryCount;
                        testCase.ConfigureQueue(options);
                    }
                );
                queue.AddConsumer<FailingConsumer>()
                    .Configure(
                        options =>
                        {
                            options.SessionsEnabled = testCase.SessionsEnabled;
                            options.MaxAutoLockRenewalDuration =
                                testCase.MaxAutoLockRenewalDuration ?? options.MaxAutoLockRenewalDuration;
                        }
                    );
            }
        );
    }

    private static void AddTopicAndConsumer(
        YetAnotherBusWrapperBuilder builder,
        IRetriesAndDeadLetteringTestCase testCase,
        string topicName
    )
    {
        string subscriptionName = GetSubscriptionName(testCase);
        builder.AddTopic<OrderPlaced>(
            testCase.EntityLogicalName,
            topic =>
            {
                if (testCase.ConfigureMessage is not null)
                {
                    topic.ConfigureMessage(testCase.ConfigureMessage);
                }

                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = topicName;
                        testCase.ConfigureTopic(options);
                    }
                );
                topic.AddSubscription<FailingConsumer>(
                    subscriptionName,
                    subscription => ConfigureSubscription(subscription, testCase, subscriptionName)
                );
            }
        );
    }

    private static void ConfigureSubscription(
        SubscriptionBuilder subscription,
        IRetriesAndDeadLetteringTestCase testCase,
        string subscriptionName
    )
    {
        subscription.ConfigureCreateOptions(
            options => options.LockDuration = testCase.LockDuration ?? options.LockDuration
        );
        subscription.Options.Configure(
            options =>
            {
                options.SubscriptionName = subscriptionName;
                options.MaxDeliveryCount = testCase.MaxDeliveryCount;
                options.SessionsEnabled = testCase.SessionsEnabled;
                options.MaxAutoLockRenewalDuration =
                    testCase.MaxAutoLockRenewalDuration ?? options.MaxAutoLockRenewalDuration;
                testCase.ConfigureSubscription(options);
            }
        );
    }

    private static async Task SendMessagesAsync(
        IHost host,
        IReadOnlyList<OrderPlaced> messages,
        CancellationToken cancellationToken
    )
    {
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        foreach (OrderPlaced message in messages)
        {
            await sender.SendAsync(message, cancellationToken: cancellationToken);
        }
    }

    private static async Task SendRawMessagesAsync(
        TestCaseScope scope,
        string queueName,
        IReadOnlyList<RawMessageDto> rawMessages,
        CancellationToken cancellationToken
    )
    {
        foreach (RawMessageDto rawMessage in rawMessages)
        {
            ServiceBusMessage message = new(Encoding.UTF8.GetBytes(rawMessage.Body))
            {
                MessageId = rawMessage.MessageId,
                ContentType = JsonContentType
            };
            await scope.Inspector.SendToQueueAsync(queueName, message, cancellationToken);
        }
    }

    private static async Task WaitForDeadLetteredMessagesAsync(
        TestCaseScope scope,
        string entityName,
        IRetriesAndDeadLetteringTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource timeoutSource = new(SettlementTimeout);
        while (!timeoutSource.IsCancellationRequested)
        {
            List<DeadLetteredMessageDto> deadLetteredMessages = await PeekDeadLetteredMessagesAsync(
                scope,
                entityName,
                testCase,
                cancellationToken
            );
            if (deadLetteredMessages.Count >= testCase.DeadLetteredMessagesToWaitFor)
            {
                return;
            }

            await Task.Delay(PollInterval, cancellationToken);
        }
    }

    private static async Task<List<PeekedMessageDto>> PeekRemainingMessagesAsync(
        TestCaseScope scope,
        string entityName,
        IRetriesAndDeadLetteringTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            return await scope.Inspector.PeekQueueAsync(entityName, cancellationToken);
        }

        return await scope.Inspector.PeekSubscriptionAsync(
            entityName,
            GetSubscriptionName(testCase),
            cancellationToken
        );
    }

    private static async Task<List<DeadLetteredMessageDto>> PeekDeadLetteredMessagesAsync(
        TestCaseScope scope,
        string entityName,
        IRetriesAndDeadLetteringTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            return await scope.Inspector.PeekQueueDeadLetterAsync(entityName, cancellationToken);
        }

        return await scope.Inspector.PeekSubscriptionDeadLetterAsync(
            entityName,
            GetSubscriptionName(testCase),
            cancellationToken
        );
    }

    private static string GetSubscriptionName(IRetriesAndDeadLetteringTestCase testCase)
    {
        return testCase.SubscriptionName
            ?? throw new InvalidOperationException(
                $"Test case {testCase.TestCaseId} consumes a subscription but has no subscription name."
            );
    }
}

internal record RetriesAndDeadLetteringTestResult(
    int TestCaseId,
    int MaxDeliveryCount,
    ConsumerFailurePlan FailurePlan,
    IReadOnlyList<OrderPlaced> SentMessages,
    IReadOnlyList<RawMessageDto> SentRawMessages,
    List<RecordedDelivery<OrderPlaced>> Deliveries,
    List<PeekedMessageDto> RemainingMessages,
    List<DeadLetteredMessageDto> DeadLetteredMessages,
    List<CapturedScopedLogDto> Logs,
    ThrownException? ThrownException
);
