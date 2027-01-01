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
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames;

[Collection(EmulatorTestCollection4.CollectionName)]
public class DefaultEntityNamesTests
{
    private const string Feature = "default-names";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public DefaultEntityNamesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task DefaultEntityNames_ShouldUseLogicalEntityNames(IDefaultEntityNamesTestCase testCase)
    {
        DefaultEntityNamesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<DefaultEntityNamesTestResult> RunAsync(
        IDefaultEntityNamesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        DeliveryRecorder<OrderPlaced> recorder = new();

        List<string> entitiesAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, recorder);
            await host.StartAsync(cancellationToken);
            entitiesAfterStart = await GetEntityNamesAsync(scope, cancellationToken);
            await SendAsync(host.Services, testCase.GetConsumedOrders(scope), recorder, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new DefaultEntityNamesTestResult(
            testCase.TestCaseId,
            entitiesAfterStart,
            recorder.GetDeliveries().Select(delivery => delivery.Message).ToList(),
            await GetEntityNamesAsync(scope, cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(
        IDefaultEntityNamesTestCase testCase,
        TestCaseScope scope,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, scope));
            }
        );
    }

    private static async Task SendAsync(
        IServiceProvider services,
        IReadOnlyList<DefaultEntityNamesOrder> orders,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        int expectedDeliveryCount = 0;
        foreach (DefaultEntityNamesOrder order in orders)
        {
            IMessageSender<OrderPlaced> sender =
                services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(order.SenderKey);
            await sender.SendAsync(order.Order, cancellationToken);
            expectedDeliveryCount++;
            await recorder.WaitForDeliveriesAsync(expectedDeliveryCount, DeliveryTimeout, cancellationToken);
        }
    }

    private static async Task<List<string>> GetEntityNamesAsync(
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<string> entityNames = await scope.GetQueueNamesAsync(cancellationToken);
        entityNames.AddRange(await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken));

        return entityNames;
    }
}

internal record DefaultEntityNamesTestResult(
    int TestCaseId,
    List<string> EntitiesAfterStart,
    List<OrderPlaced> DeliveredMessages,
    List<string> EntitiesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
