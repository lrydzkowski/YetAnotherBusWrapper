using System.Globalization;
using Azure.Messaging.ServiceBus.Administration;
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
using YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending;

[Collection(EmulatorTestCollection6.CollectionName)]
public class BestEffortSendingTests
{
    private const string Feature = "best-effort-sending";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public BestEffortSendingTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task BestEffortSending_ShouldReturnSkippedOrFailedInsteadOfThrowing(
        IBestEffortSendingTestCase testCase
    )
    {
        BestEffortSendingTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<BestEffortSendingTestResult> RunAsync(
        IBestEffortSendingTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = await PrepareQueueAsync(testCase, scope, cancellationToken);
        string topicName = await PrepareTopicAsync(testCase, scope, cancellationToken);

        SendOutcomeDto? queueSend = null;
        SendOutcomeDto? topicSend = null;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, queueName, topicName);
            await host.StartAsync(cancellationToken);
            queueSend = await SendAsync(
                host,
                testCase.QueueMessages,
                testCase.QueueSendOptions,
                GetQueueSendToken(testCase, cancellationToken)
            );
            topicSend = await SendAsync(host, testCase.TopicMessages, null, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<PeekedMessageDto> queuedMessages = testCase.QueueExistsBeforeStart
            ? await scope.Inspector.PeekQueueAsync(queueName, cancellationToken)
            : [];

        return new BestEffortSendingTestResult(
            testCase.TestCaseId,
            queueSend,
            topicSend,
            queuedMessages.Select(message => message.MessageId).ToList(),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<string> PrepareQueueAsync(
        IBestEffortSendingTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        string queueName = scope.GetQueueName(testCase.QueueLogicalName);
        if (!testCase.QueueExistsBeforeStart)
        {
            return queueName;
        }

        CreateQueueOptions queueOptions = new(queueName) { RequiresSession = testCase.QueueRequiresSession };
        await scope.Inspector.CreateQueueAsync(queueOptions, cancellationToken);

        return queueName;
    }

    private static async Task<string> PrepareTopicAsync(
        IBestEffortSendingTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        if (!testCase.TopicExistsBeforeStart)
        {
            return scope.GetTopicName(testCase.TopicLogicalName);
        }

        return await scope.CreateTopicAsync(testCase.TopicLogicalName, cancellationToken);
    }

    private static CancellationToken GetQueueSendToken(
        IBestEffortSendingTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        return testCase.CancelSend ? new CancellationToken(true) : cancellationToken;
    }

    private static async Task<SendOutcomeDto?> SendAsync<TMessage>(
        IHost host,
        IReadOnlyList<TMessage> messages,
        SendOptions? options,
        CancellationToken cancellationToken
    )
    {
        if (messages.Count == 0)
        {
            return null;
        }

        IMessageSender<TMessage> sender = host.Services.GetRequiredService<IMessageSender<TMessage>>();

        return await SendOutcomeDto.CaptureAsync(
            () => sender.SendAsync(messages, options, cancellationToken)
        );
    }

    private static IHost BuildHost(
        IBestEffortSendingTestCase testCase,
        TestCaseScope scope,
        string queueName,
        string topicName
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace()
                        .Configure(
                            options =>
                            {
                                scope.ConfigureNamespace(options);
                                testCase.ConfigureQueueNamespace(options);
                            }
                        );
                    builder.AddNamespace(testCase.TopicNamespaceName)
                        .Configure(
                            options =>
                            {
                                scope.ConfigureNamespace(options);
                                testCase.ConfigureTopicNamespace(options);
                            }
                        );
                    builder.AddQueue<ReportGenerated>(
                        testCase.QueueLogicalName,
                        queue =>
                        {
                            queue.ConfigureMessage(testCase.ConfigureQueueMessage);
                            queue.Options.Configure(
                                options =>
                                {
                                    options.QueueName = queueName;
                                    testCase.ConfigureQueue(options);
                                }
                            );
                        }
                    );
                    builder.AddTopic<OrderPlaced>(
                        testCase.TopicLogicalName,
                        topic =>
                        {
                            topic.UseNamespace(testCase.TopicNamespaceName);
                            topic.Options.Configure(
                                options =>
                                {
                                    options.TopicName = topicName;
                                    testCase.ConfigureTopic(options);
                                }
                            );
                        }
                    );
                }
            )
        );
    }
}

internal record BestEffortSendingTestResult(
    int TestCaseId,
    SendOutcomeDto? QueueSend,
    SendOutcomeDto? TopicSend,
    List<string> QueuedMessageIds,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
