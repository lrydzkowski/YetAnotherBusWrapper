using System.Globalization;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection;

[Collection(EmulatorTestCollection5.CollectionName)]
public class DuplicateDetectionTests
{
    private const string Feature = "duplicate-detection";
    private const string ForwardingMarkerMessageId = "forwarding-marker";

    private static readonly TimeSpan ForwardingTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan ForwardingPollInterval = TimeSpan.FromMilliseconds(250);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public DuplicateDetectionTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task DuplicateDetection_ShouldDropMessagesWithRepeatedMessageId(IDuplicateDetectionTestCase testCase)
    {
        object result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<object> RunAsync(IDuplicateDetectionTestCase testCase, CancellationToken cancellationToken)
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            return await RunQueueAsync(testCase, scope, cancellationToken);
        }

        return await RunTopicAsync(testCase, scope, cancellationToken);
    }

    private static async Task<DuplicateDetectionTestResult> RunQueueAsync(
        IDuplicateDetectionTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        string queueName = scope.GetQueueName(testCase.EntityLogicalName);

        List<SendResult> sendResults = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildQueueHost(testCase, scope, queueName);
            await host.StartAsync(cancellationToken);
            sendResults.AddRange(await SendAllAsync(host, testCase, cancellationToken));
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        QueuePropertiesDto? queue = await scope.Inspector.GetQueueAsync(queueName, cancellationToken);
        List<PeekedMessageDto> queuedMessages = await scope.Inspector.PeekQueueAsync(queueName, cancellationToken);

        return new DuplicateDetectionTestResult(
            testCase.TestCaseId,
            testCase.SendCalls,
            sendResults,
            queue,
            queuedMessages,
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<TopicDuplicateDetectionTestResult> RunTopicAsync(
        IDuplicateDetectionTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        string topicName = scope.GetTopicName(testCase.EntityLogicalName);
        string subscriptionName = testCase.SubscriptionName
            ?? throw new InvalidOperationException(
                $"Test case {testCase.TestCaseId} sends to a topic but doesn't define a subscription name."
            );

        List<SendResult> sendResults = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildTopicHost(testCase, scope, topicName);
            await host.StartAsync(cancellationToken);
            await scope.Inspector.CreateSubscriptionAsync(topicName, subscriptionName, cancellationToken);
            sendResults.AddRange(await SendAllAsync(host, testCase, cancellationToken));
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        TopicPropertiesDto? topic = await scope.Inspector.GetTopicAsync(topicName, cancellationToken);
        List<PeekedMessageDto> subscriptionMessages = await PeekSubscriptionAfterForwardingAsync(
            scope,
            topicName,
            subscriptionName,
            cancellationToken
        );

        return new TopicDuplicateDetectionTestResult(
            testCase.TestCaseId,
            testCase.EntityKind,
            testCase.SendCalls,
            sendResults,
            topic,
            subscriptionMessages,
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<List<PeekedMessageDto>> PeekSubscriptionAfterForwardingAsync(
        TestCaseScope scope,
        string topicName,
        string subscriptionName,
        CancellationToken cancellationToken
    )
    {
        ServiceBusMessage marker = new() { MessageId = ForwardingMarkerMessageId };
        await scope.Inspector.SendToTopicAsync(topicName, marker, cancellationToken);
        List<PeekedMessageDto> messages = await WaitForForwardingMarkerAsync(
            scope,
            topicName,
            subscriptionName,
            cancellationToken
        );

        return messages.Where(message => message.MessageId != ForwardingMarkerMessageId).ToList();
    }

    private static async Task<List<PeekedMessageDto>> WaitForForwardingMarkerAsync(
        TestCaseScope scope,
        string topicName,
        string subscriptionName,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource timeoutSource = new(ForwardingTimeout);
        while (!timeoutSource.IsCancellationRequested)
        {
            List<PeekedMessageDto> messages = await scope.Inspector.PeekSubscriptionAsync(
                topicName,
                subscriptionName,
                cancellationToken
            );
            if (messages.Any(message => message.MessageId == ForwardingMarkerMessageId))
            {
                return messages;
            }

            await Task.Delay(ForwardingPollInterval, cancellationToken);
        }

        throw new TimeoutException(
            $"The forwarding marker didn't reach subscription '{topicName}/{subscriptionName}' within {ForwardingTimeout}."
        );
    }

    private static async Task<List<SendResult>> SendAllAsync(
        IHost host,
        IDuplicateDetectionTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        List<SendResult> sendResults = [];
        foreach (IReadOnlyList<OrderPlaced> messages in testCase.SendCalls)
        {
            sendResults.Add(await sender.SendAsync(messages, cancellationToken: cancellationToken));
        }

        return sendResults;
    }

    private static IHost BuildQueueHost(IDuplicateDetectionTestCase testCase, TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(scope.ConfigureNamespace);
                    builder.AddQueue<OrderPlaced>(
                        testCase.EntityLogicalName,
                        queue =>
                        {
                            queue.ConfigureMessage(testCase.ConfigureMessage);
                            queue.Options.Configure(
                                options =>
                                {
                                    options.QueueName = queueName;
                                    options.CreateOnStartup = testCase.CreateOnStartup;
                                    options.FailStartupOnProvisioningError = testCase.FailStartupOnProvisioningError;
                                    options.DuplicateDetectionWindow = testCase.DuplicateDetectionWindow;
                                }
                            );
                        }
                    );
                }
            )
        );
    }

    private static IHost BuildTopicHost(IDuplicateDetectionTestCase testCase, TestCaseScope scope, string topicName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(scope.ConfigureNamespace);
                    builder.AddTopic<OrderPlaced>(
                        testCase.EntityLogicalName,
                        topic =>
                        {
                            topic.ConfigureMessage(testCase.ConfigureMessage);
                            topic.Options.Configure(
                                options =>
                                {
                                    options.TopicName = topicName;
                                    options.CreateOnStartup = testCase.CreateOnStartup;
                                    options.FailStartupOnProvisioningError = testCase.FailStartupOnProvisioningError;
                                    options.DuplicateDetectionWindow = testCase.DuplicateDetectionWindow;
                                }
                            );
                        }
                    );
                }
            )
        );
    }
}

internal record DuplicateDetectionTestResult(
    int TestCaseId,
    IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls,
    List<SendResult> SendResults,
    QueuePropertiesDto? Queue,
    List<PeekedMessageDto> QueuedMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);

internal record TopicDuplicateDetectionTestResult(
    int TestCaseId,
    ConsumerEntityKind EntityKind,
    IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls,
    List<SendResult> SendResults,
    TopicPropertiesDto? Topic,
    List<PeekedMessageDto> SubscriptionMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
