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
using YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching;

[Collection(EmulatorTestCollection6.CollectionName)]
public class BatchingTests
{
    private const string Feature = "batching";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public BatchingTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Batching_ShouldSendCollectionInBatchesThatFit(IBatchingTestCase testCase)
    {
        BatchingTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<BatchingTestResult> RunAsync(IBatchingTestCase testCase, CancellationToken cancellationToken)
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = await PrepareQueueAsync(testCase, scope, cancellationToken);

        SendResult? sendResult = null;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, queueName);
            await host.StartAsync(cancellationToken);
            IMessageSender<ReportGenerated> sender =
                host.Services.GetRequiredService<IMessageSender<ReportGenerated>>();
            sendResult = await SendAsync(sender, testCase, GetSendToken(testCase, cancellationToken));
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<PeekedMessageDto> queuedMessages = await scope.Inspector.PeekQueueAsync(queueName, cancellationToken);

        return new BatchingTestResult(
            testCase.TestCaseId,
            testCase.Messages.Select(SentReportDto.From).ToList(),
            sendResult,
            queuedMessages.Select(QueuedReportDto.From).ToList(),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task<string> PrepareQueueAsync(
        IBatchingTestCase testCase,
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

    private static CancellationToken GetSendToken(IBatchingTestCase testCase, CancellationToken cancellationToken)
    {
        return testCase.CancelSend ? new CancellationToken(true) : cancellationToken;
    }

    private static async Task<SendResult> SendAsync(
        IMessageSender<ReportGenerated> sender,
        IBatchingTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.SendAsSingleMessage)
        {
            return await sender.SendAsync(testCase.Messages.Single(), testCase.SendOptions, cancellationToken);
        }

        if (testCase.SendWithTokenOnly)
        {
            return await sender.SendAsync(testCase.Messages, cancellationToken);
        }

        return await sender.SendAsync(testCase.Messages, testCase.SendOptions, cancellationToken);
    }

    private static IHost BuildHost(IBatchingTestCase testCase, TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(scope.ConfigureNamespace);
                    builder.AddQueue<ReportGenerated>(
                        testCase.QueueLogicalName,
                        queue => queue.Options.Configure(options => options.QueueName = queueName)
                    );
                }
            )
        );
    }
}

internal record BatchingTestResult(
    int TestCaseId,
    List<SentReportDto> SentMessages,
    SendResult? SendResult,
    List<QueuedReportDto> QueuedMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
