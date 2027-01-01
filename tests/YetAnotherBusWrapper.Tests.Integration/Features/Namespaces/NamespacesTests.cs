using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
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
using YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces;

[Collection(EmulatorTestCollection2.CollectionName)]
public class NamespacesTests
{
    private const string Feature = "namespaces";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public NamespacesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Namespaces_ShouldConnectTheirEntities(INamespacesTestCase testCase)
    {
        NamespacesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<NamespacesTestResult> RunAsync(
        INamespacesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await using WebSocketRelay firstRelay = new(scope.ConnectionString);
        await using WebSocketRelay secondRelay = new(scope.ConnectionString);
        await CreateExistingQueuesAsync(testCase, scope, cancellationToken);
        NamespacesContext context = new(scope, firstRelay.ConnectionString, secondRelay.ConnectionString);
        DeliveryRecorder<OrderPlaced> recorder = new();

        List<string> entitiesAfterStart;
        List<NamespacesOrderOutcomeDto> sendOutcomes;
        List<NamespacesHealthDto> health;
        using (IHost host = BuildHost(testCase, context, recorder))
        {
            await host.StartAsync(cancellationToken);
            testCase.ChangeSettingsAfterStart();
            entitiesAfterStart = await GetEntityNamesAsync(scope, cancellationToken);
            sendOutcomes = await SendAsync(host.Services, testCase.Orders, recorder, cancellationToken);
            health = await GetHealthAsync(host.Services, cancellationToken);
            await host.StopAsync(cancellationToken);
        }

        return new NamespacesTestResult(
            testCase.TestCaseId,
            firstRelay.WebSocketCount,
            secondRelay.WebSocketCount,
            entitiesAfterStart,
            sendOutcomes,
            recorder.GetDeliveries(),
            health,
            await GetEntityNamesAsync(scope, cancellationToken),
            scope.Logs.GetLogs()
        );
    }

    private static async Task CreateExistingQueuesAsync(
        INamespacesTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        foreach (string queue in testCase.ExistingQueues)
        {
            await scope.CreateQueueAsync(queue, cancellationToken);
        }
    }

    private static IHost BuildHost(
        INamespacesTestCase testCase,
        NamespacesContext context,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            context.Scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, context));
            }
        );
    }

    private static async Task<List<NamespacesOrderOutcomeDto>> SendAsync(
        IServiceProvider services,
        IReadOnlyList<NamespacesOrder> orders,
        DeliveryRecorder<OrderPlaced> recorder,
        CancellationToken cancellationToken
    )
    {
        List<NamespacesOrderOutcomeDto> outcomes = [];
        int expectedDeliveryCount = 0;
        foreach (NamespacesOrder order in orders)
        {
            IMessageSender<OrderPlaced> sender =
                services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(order.SenderKey);
            SendOutcomeDto outcome = await SendOutcomeDto.CaptureAsync(
                () => sender.SendAsync(order.Order, cancellationToken)
            );
            outcomes.Add(new NamespacesOrderOutcomeDto(order.SenderKey, outcome));
            expectedDeliveryCount += order.ExpectedDeliveryCount;
            await recorder.WaitForDeliveriesAsync(expectedDeliveryCount, DeliveryTimeout, cancellationToken);
        }

        return outcomes;
    }

    private static async Task<List<NamespacesHealthDto>> GetHealthAsync(
        IServiceProvider services,
        CancellationToken cancellationToken
    )
    {
        HealthReport report = await services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(cancellationToken);

        return report.Entries.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => new NamespacesHealthDto(entry.Key, entry.Value.Status, entry.Value.Description))
            .ToList();
    }

    private static async Task<List<string>> GetEntityNamesAsync(
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<string> entityNames = await scope.GetQueueNamesAsync(cancellationToken);
        foreach (string topicName in await scope.GetTopicNamesAsync(cancellationToken))
        {
            entityNames.Add(topicName);
            List<SubscriptionPropertiesDto> subscriptions = await scope.Inspector.GetSubscriptionsAsync(
                topicName,
                cancellationToken
            );
            entityNames.AddRange(subscriptions.Select(subscription => $"{topicName}/{subscription.SubscriptionName}"));
        }

        return entityNames;
    }
}

internal record NamespacesTestResult(
    int TestCaseId,
    int FirstWebSocketCount,
    int SecondWebSocketCount,
    List<string> EntitiesAfterStart,
    List<NamespacesOrderOutcomeDto> SendOutcomes,
    List<RecordedDelivery<OrderPlaced>> Deliveries,
    List<NamespacesHealthDto> Health,
    List<string> EntitiesAfterStop,
    List<CapturedLogDto> Logs
);
