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
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization;

[Collection(EmulatorTestCollection6.CollectionName)]
public class SerializationTests
{
    private const string Feature = "serialization";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public SerializationTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Serialization_ShouldRoundTripMessageThroughConfiguredSerializer(
        ISerializationTestCase testCase
    )
    {
        SerializationTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<SerializationTestResult> RunAsync(
        ISerializationTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = await PrepareQueueAsync(testCase, scope, cancellationToken);
        DeliveryRecorder<OrderPlaced> recorder = new();

        SendResult? sendResult = null;
        List<PeekedMessageDto> peekedMessages = [];
        ThrownException? thrownException = null;
        try
        {
            sendResult = await SendAsync(testCase, scope, queueName, cancellationToken);
            peekedMessages = await scope.Inspector.PeekQueueAsync(queueName, cancellationToken);
            await ConsumeAsync(testCase, scope, queueName, recorder, cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<PeekedMessageDto> remainingMessages = await scope.Inspector.PeekQueueAsync(queueName, cancellationToken);
        List<DeadLetteredMessageDto> deadLetteredMessages = await scope.Inspector.PeekQueueDeadLetterAsync(
            queueName,
            cancellationToken
        );

        return new SerializationTestResult(
            testCase.TestCaseId,
            testCase.Message,
            sendResult,
            peekedMessages,
            recorder.GetDeliveries(),
            remainingMessages,
            deadLetteredMessages,
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<string> PrepareQueueAsync(
        ISerializationTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        if (!testCase.QueueExistsBeforeStart)
        {
            return scope.GetQueueName(testCase.QueueLogicalName);
        }

        return await scope.CreateQueueAsync(testCase.QueueLogicalName, cancellationToken);
    }

    private static async Task<SendResult?> SendAsync(
        ISerializationTestCase testCase,
        TestCaseScope scope,
        string queueName,
        CancellationToken cancellationToken
    )
    {
        ServiceBusMessage? rawMessage = testCase.CreateRawMessage();
        if (rawMessage is not null)
        {
            await scope.Inspector.SendToQueueAsync(queueName, rawMessage, cancellationToken);

            return null;
        }

        using IHost host = BuildSenderHost(testCase, scope, queueName);
        await host.StartAsync(cancellationToken);
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        SendResult sendResult = await sender.SendAsync(testCase.Message, cancellationToken: cancellationToken);
        await host.StopAsync(cancellationToken);

        return sendResult;
    }

    private static async Task ConsumeAsync(
        ISerializationTestCase testCase,
        TestCaseScope scope,
        string queueName,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        using IHost host = BuildConsumerHost(testCase, scope, queueName, recorder);
        await host.StartAsync(cancellationToken);
        await recorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);
        await host.StopAsync(cancellationToken);
    }

    private static IHost BuildSenderHost(ISerializationTestCase testCase, TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder => ConfigureBus(builder, testCase, scope, queueName, false)
            )
        );
    }

    private static IHost BuildConsumerHost(
        ISerializationTestCase testCase,
        TestCaseScope scope,
        string queueName,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(
                    builder => ConfigureBus(builder, testCase, scope, queueName, true)
                );
            }
        );
    }

    private static void ConfigureBus(
        YetAnotherBusWrapperBuilder builder,
        ISerializationTestCase testCase,
        TestCaseScope scope,
        string queueName,
        bool registerConsumer
    )
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            testCase.QueueLogicalName,
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = queueName);
                if (registerConsumer)
                {
                    queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
                }
            }
        );
        testCase.ConfigureBus(builder);
    }
}

internal record SerializationTestResult(
    int TestCaseId,
    OrderPlaced SentMessage,
    SendResult? SendResult,
    List<PeekedMessageDto> PeekedMessages,
    List<RecordedDelivery<OrderPlaced>> Deliveries,
    List<PeekedMessageDto> RemainingMessages,
    List<DeadLetteredMessageDto> DeadLetteredMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
