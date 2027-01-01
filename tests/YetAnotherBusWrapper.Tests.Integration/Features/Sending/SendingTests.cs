using System.Globalization;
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
using YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending;

[Collection(EmulatorTestCollection6.CollectionName)]
public class SendingTests
{
    private const string Feature = "sending";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public SendingTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Sending_ShouldPutSerializedMessageOnQueue(ISendingTestCase testCase)
    {
        SendingTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<SendingTestResult> RunAsync(ISendingTestCase testCase, CancellationToken cancellationToken)
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = await PrepareQueueAsync(testCase, scope, cancellationToken);

        SendResult? sendResult = null;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, queueName);
            await host.StartAsync(cancellationToken);
            IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
            sendResult = await SendAsync(sender, testCase, GetSendToken(testCase, cancellationToken));
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<PeekedMessageDto> queuedMessages = await scope.Inspector.PeekQueueAsync(queueName, cancellationToken);

        return new SendingTestResult(
            testCase.TestCaseId,
            testCase.Message,
            sendResult,
            queuedMessages,
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<string> PrepareQueueAsync(
        ISendingTestCase testCase,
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

    private static CancellationToken GetSendToken(ISendingTestCase testCase, CancellationToken cancellationToken)
    {
        return testCase.CancelSend ? new CancellationToken(true) : cancellationToken;
    }

    private static async Task<SendResult> SendAsync(
        IMessageSender<OrderPlaced> sender,
        ISendingTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.SendWithTokenOnly)
        {
            return await sender.SendAsync(testCase.Message, cancellationToken);
        }

        return await sender.SendAsync(testCase.Message, cancellationToken: cancellationToken);
    }

    private static IHost BuildHost(ISendingTestCase testCase, TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(scope.ConfigureNamespace);
                    builder.AddQueue<OrderPlaced>(
                        testCase.QueueLogicalName,
                        queue =>
                        {
                            queue.ConfigureMessage(testCase.ConfigureMessage);
                            queue.Options.Configure(options => options.QueueName = queueName);
                        }
                    );
                    testCase.ConfigureBus(builder);
                }
            )
        );
    }
}

internal record SendingTestResult(
    int TestCaseId,
    OrderPlaced SentMessage,
    SendResult? SendResult,
    List<PeekedMessageDto> QueuedMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
