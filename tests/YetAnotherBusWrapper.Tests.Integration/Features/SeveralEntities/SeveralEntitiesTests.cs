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
using YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities;

[Collection(EmulatorTestCollection4.CollectionName)]
public class SeveralEntitiesTests
{
    private const string Feature = "several-entities";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan ForwardingTimeout = TimeSpan.FromSeconds(10);

    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public SeveralEntitiesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task SeveralEntities_ShouldShareMessageType(ISeveralEntitiesTestCase testCase)
    {
        SeveralEntitiesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings).UseParameters(testCase.TestCaseId.ToString("D3"));
    }

    private async Task<SeveralEntitiesTestResult> RunAsync(
        ISeveralEntitiesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await PrepareEntitiesAsync(testCase, scope, cancellationToken);
        DeliveryRecorder<OrderPlaced> recorder = new();
        List<SenderOutcomeDto> sendOutcomes = [];

        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, recorder);
            await host.StartAsync(cancellationToken);
            sendOutcomes.AddRange(await SendAsync(host.Services, testCase, recorder, cancellationToken));
            await host.StopAsync(cancellationToken);
            await DisposeServicesAsync(host.Services, testCase.DisposeAsynchronously);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<RecordedDelivery<OrderPlaced>> deliveries = recorder.GetDeliveries();
        int sentMessageCount = sendOutcomes.Sum(outcome => outcome.Outcome.Result?.MessageIds.Count ?? 0);

        return new SeveralEntitiesTestResult(
            testCase.TestCaseId,
            sendOutcomes,
            deliveries,
            await WaitForRemainingMessagesAsync(
                testCase,
                scope,
                sentMessageCount - deliveries.Count,
                cancellationToken
            ),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task PrepareEntitiesAsync(
        ISeveralEntitiesTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        foreach (string queueLogicalName in testCase.QueueLogicalNames)
        {
            await scope.CreateQueueAsync(queueLogicalName, cancellationToken);
        }

        foreach (string topicLogicalName in testCase.TopicLogicalNames)
        {
            string topicName = await scope.CreateTopicAsync(topicLogicalName, cancellationToken);
            await scope.Inspector.CreateSubscriptionAsync(topicName, testCase.SubscriptionName, cancellationToken);
        }
    }

    private static IHost BuildHost(
        ISeveralEntitiesTestCase testCase,
        TestCaseScope scope,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        RegisterEntities(builder, testCase, scope);
                        testCase.RegisterConsumers(builder);
                    }
                );
            }
        );
    }

    private static void RegisterEntities(
        YetAnotherBusWrapperBuilder builder,
        ISeveralEntitiesTestCase testCase,
        TestCaseScope scope
    )
    {
        foreach (string queueLogicalName in testCase.QueueLogicalNames)
        {
            builder.AddQueue<OrderPlaced>(queueLogicalName)
                .Configure(
                    options =>
                    {
                        options.ConnectionString = scope.ConnectionString;
                        options.QueueName = scope.GetQueueName(queueLogicalName);
                    }
                );
        }

        foreach (string topicLogicalName in testCase.TopicLogicalNames)
        {
            builder.AddTopic<OrderPlaced>(topicLogicalName)
                .Configure(
                    options =>
                    {
                        options.ConnectionString = scope.ConnectionString;
                        options.TopicName = scope.GetTopicName(topicLogicalName);
                    }
                );
        }
    }

    private static async Task<List<SenderOutcomeDto>> SendAsync(
        IServiceProvider services,
        ISeveralEntitiesTestCase testCase,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        List<IMessageSender<OrderPlaced>> senders = [];
        List<SenderOutcomeDto> outcomes = [];
        foreach (SenderMessage message in testCase.Messages)
        {
            int? senderInstance = null;
            SendOutcomeDto outcome = await SendOutcomeDto.CaptureAsync(
                () =>
                {
                    IMessageSender<OrderPlaced> sender = ResolveSender(services, message.SenderKey);
                    senderInstance = GetInstanceNumber(senders, sender);

                    return sender.SendAsync(message.Message, cancellationToken: cancellationToken);
                }
            );
            outcomes.Add(new SenderOutcomeDto(message.SenderKey, senderInstance, outcome));
            if (testCase.MessagesAreConsumed)
            {
                await recorder.WaitForDeliveriesAsync(outcomes.Count, DeliveryTimeout, cancellationToken);
            }
        }

        return outcomes;
    }

    private static IMessageSender<OrderPlaced> ResolveSender(IServiceProvider services, string? senderKey)
    {
        return senderKey is null
            ? services.GetRequiredService<IMessageSender<OrderPlaced>>()
            : services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(senderKey);
    }

    private static int GetInstanceNumber(
        List<IMessageSender<OrderPlaced>> senders,
        IMessageSender<OrderPlaced> sender
    )
    {
        if (!senders.Contains(sender))
        {
            senders.Add(sender);
        }

        return senders.IndexOf(sender) + 1;
    }

    private static async Task DisposeServicesAsync(IServiceProvider services, bool disposeAsynchronously)
    {
        if (disposeAsynchronously)
        {
            await ((IAsyncDisposable)services).DisposeAsync();

            return;
        }

        ((IDisposable)services).Dispose();
    }

    private static async Task<List<EntityMessagesDto>> WaitForRemainingMessagesAsync(
        ISeveralEntitiesTestCase testCase,
        TestCaseScope scope,
        int expectedCount,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource timeoutSource = new(ForwardingTimeout);
        while (true)
        {
            List<EntityMessagesDto> messages = await GetRemainingMessagesAsync(testCase, scope, cancellationToken);
            if (messages.Sum(entity => entity.Messages.Count) >= expectedCount || timeoutSource.IsCancellationRequested)
            {
                return messages;
            }

            await Task.Delay(PollInterval, cancellationToken);
        }
    }

    private static async Task<List<EntityMessagesDto>> GetRemainingMessagesAsync(
        ISeveralEntitiesTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<EntityMessagesDto> remainingMessages = [];
        foreach (string queueName in testCase.QueueLogicalNames.Select(scope.GetQueueName))
        {
            remainingMessages.Add(
                new EntityMessagesDto(queueName, await scope.Inspector.PeekQueueAsync(queueName, cancellationToken))
            );
        }

        foreach (string topicName in testCase.TopicLogicalNames.Select(scope.GetTopicName))
        {
            List<PeekedMessageDto> messages = await scope.Inspector.PeekSubscriptionAsync(
                topicName,
                testCase.SubscriptionName,
                cancellationToken
            );
            remainingMessages.Add(new EntityMessagesDto($"{topicName}/{testCase.SubscriptionName}", messages));
        }

        return remainingMessages;
    }
}

internal record SeveralEntitiesTestResult(
    int TestCaseId,
    List<SenderOutcomeDto> SendOutcomes,
    List<RecordedDelivery<OrderPlaced>> Deliveries,
    List<EntityMessagesDto> RemainingMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
