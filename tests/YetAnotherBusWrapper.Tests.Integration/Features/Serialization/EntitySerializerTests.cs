using System.Globalization;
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
using YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization;

[Collection(EmulatorTestCollection6.CollectionName)]
public class EntitySerializerTests
{
    private const string Feature = "serialization";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan ForwardingTimeout = TimeSpan.FromSeconds(10);

    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public EntitySerializerTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.GenerateEntitySerializerTestCases().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Serialization_ShouldUseSerializerOfEntity(IEntitySerializerTestCase testCase)
    {
        EntitySerializerTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<EntitySerializerTestResult> RunAsync(
        IEntitySerializerTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await PrepareEntitiesAsync(testCase, scope, cancellationToken);
        DeliveryRecorder<OrderPlaced> recorder = new();

        List<EntityMessagesDto> peekedMessages = [];
        ThrownException? thrownException = null;
        try
        {
            await SendAsync(testCase, scope, cancellationToken);
            peekedMessages = await WaitForSentMessagesAsync(testCase, scope, cancellationToken);
            await ConsumeAsync(testCase, scope, recorder, cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new EntitySerializerTestResult(
            testCase.TestCaseId,
            testCase.Messages,
            peekedMessages,
            GetDeliveredMessages(recorder),
            await PeekEntitiesAsync(testCase, scope, cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task PrepareEntitiesAsync(
        IEntitySerializerTestCase testCase,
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

    private static async Task SendAsync(
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        using IHost host = BuildSenderHost(testCase, scope);
        await host.StartAsync(cancellationToken);
        foreach (EntityMessage message in testCase.Messages)
        {
            IMessageSender<OrderPlaced> sender =
                host.Services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(message.LogicalEntityName);
            await sender.SendAsync(message.Message, cancellationToken: cancellationToken);
        }

        await host.StopAsync(cancellationToken);
    }

    private static async Task ConsumeAsync(
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        using IHost host = BuildConsumerHost(testCase, scope, recorder);
        await host.StartAsync(cancellationToken);
        await recorder.WaitForDeliveriesAsync(testCase.Messages.Count, DeliveryTimeout, cancellationToken);
        await host.StopAsync(cancellationToken);
    }

    private static IHost BuildSenderHost(IEntitySerializerTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                testCase.ConfigureServices(services);
                services.AddYetAnotherBusWrapper(
                    builder => ConfigureBus(builder, testCase, scope, false)
                );
            }
        );
    }

    private static IHost BuildConsumerHost(
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                testCase.ConfigureServices(services);
                services.AddYetAnotherBusWrapper(
                    builder => ConfigureBus(builder, testCase, scope, true)
                );
            }
        );
    }

    private static void ConfigureBus(
        YetAnotherBusWrapperBuilder builder,
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        bool registerConsumers
    )
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        foreach (string queueLogicalName in testCase.QueueLogicalNames)
        {
            builder.AddQueue<OrderPlaced>(
                queueLogicalName,
                queue => ConfigureQueue(queue, testCase, scope, queueLogicalName, registerConsumers)
            );
        }

        foreach (string topicLogicalName in testCase.TopicLogicalNames)
        {
            builder.AddTopic<OrderPlaced>(
                topicLogicalName,
                topic => ConfigureTopic(topic, testCase, scope, topicLogicalName, registerConsumers)
            );
        }

        testCase.ConfigureBus(builder);
    }

    private static void ConfigureQueue(
        QueueBuilder<OrderPlaced> queue,
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        string queueLogicalName,
        bool registerConsumer
    )
    {
        queue.Options.Configure(
            options =>
            {
                options.QueueName = scope.GetQueueName(queueLogicalName);
                testCase.ConfigureQueue(queueLogicalName, options);
            }
        );
        if (registerConsumer)
        {
            queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
        }
    }

    private static void ConfigureTopic(
        TopicBuilder<OrderPlaced> topic,
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        string topicLogicalName,
        bool registerConsumer
    )
    {
        topic.Options.Configure(
            options =>
            {
                options.TopicName = scope.GetTopicName(topicLogicalName);
                testCase.ConfigureTopic(topicLogicalName, options);
            }
        );
        if (registerConsumer)
        {
            topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                testCase.SubscriptionName,
                subscription => subscription.Options.Configure(
                    options => options.SubscriptionName = testCase.SubscriptionName
                )
            );
        }
    }

    private static async Task<List<EntityMessagesDto>> WaitForSentMessagesAsync(
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource timeoutSource = new(ForwardingTimeout);
        while (true)
        {
            List<EntityMessagesDto> messages = await PeekEntitiesAsync(testCase, scope, cancellationToken);
            if (messages.Sum(entity => entity.Messages.Count) >= testCase.Messages.Count
                || timeoutSource.IsCancellationRequested)
            {
                return messages;
            }

            await Task.Delay(PollInterval, cancellationToken);
        }
    }

    private static async Task<List<EntityMessagesDto>> PeekEntitiesAsync(
        IEntitySerializerTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<EntityMessagesDto> entityMessages = [];
        foreach (string queueName in testCase.QueueLogicalNames.Select(scope.GetQueueName))
        {
            entityMessages.Add(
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
            entityMessages.Add(new EntityMessagesDto($"{topicName}/{testCase.SubscriptionName}", messages));
        }

        return entityMessages;
    }

    private static List<OrderPlaced> GetDeliveredMessages(DeliveryRecorder<OrderPlaced> recorder)
    {
        return recorder.GetDeliveries()
            .Select(delivery => delivery.Message)
            .OrderBy(message => message.Quantity)
            .ToList();
    }
}

internal record EntitySerializerTestResult(
    int TestCaseId,
    IReadOnlyList<EntityMessage> SentMessages,
    List<EntityMessagesDto> PeekedMessages,
    List<OrderPlaced> DeliveredMessages,
    List<EntityMessagesDto> RemainingMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
