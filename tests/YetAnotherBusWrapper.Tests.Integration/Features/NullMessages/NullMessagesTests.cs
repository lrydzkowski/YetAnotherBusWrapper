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
using YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages;

[Collection(EmulatorTestCollection6.CollectionName)]
public class NullMessagesTests
{
    private const string Feature = "null-messages";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public NullMessagesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task NullMessages_ShouldThrowBeforeAnythingIsSent(INullMessagesTestCase testCase)
    {
        NullMessagesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<NullMessagesTestResult> RunAsync(
        INullMessagesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string queueName = await PrepareQueueAsync(testCase, scope, cancellationToken);

        using IHost host = BuildHost(testCase, scope, queueName);
        await host.StartAsync(cancellationToken);
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        SendOutcomeDto sendOutcome = await SendOutcomeDto.CaptureAsync(
            () => SendAsync(sender, testCase, cancellationToken)
        );
        await host.StopAsync(cancellationToken);
        List<PeekedMessageDto> queuedMessages = testCase.QueueExistsBeforeStart
            ? await scope.Inspector.PeekQueueAsync(queueName, cancellationToken)
            : [];

        return new NullMessagesTestResult(
            testCase.TestCaseId,
            sendOutcome,
            queuedMessages,
            scope.Logs.GetLogs()
        );
    }

    private static async Task<string> PrepareQueueAsync(
        INullMessagesTestCase testCase,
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

    private static Task<SendResult> SendAsync(
        IMessageSender<OrderPlaced> sender,
        INullMessagesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.SendAsCollection)
        {
            return sender.SendAsync(testCase.Messages, cancellationToken: cancellationToken);
        }

        return sender.SendAsync(testCase.Messages.Single(), cancellationToken: cancellationToken);
    }

    private static IHost BuildHost(INullMessagesTestCase testCase, TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(scope.ConfigureNamespace);
                    builder.AddQueue<OrderPlaced>(
                        testCase.QueueLogicalName,
                        queue => queue.Options.Configure(
                            options =>
                            {
                                options.QueueName = queueName;
                                testCase.ConfigureQueue(options);
                            }
                        )
                    );
                }
            )
        );
    }
}

internal record NullMessagesTestResult(
    int TestCaseId,
    SendOutcomeDto SendOutcome,
    List<PeekedMessageDto> QueuedMessages,
    List<CapturedLogDto> Logs
);
