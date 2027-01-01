using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration;

[Collection(EmulatorTestCollection5.CollectionName)]
public class ServiceRegistrationTests
{
    private const string Feature = "service-registration";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public ServiceRegistrationTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task ServiceRegistration_ShouldShareRegistryAcrossCalls(IServiceRegistrationTestCase testCase)
    {
        ServiceRegistrationTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<ServiceRegistrationTestResult> RunAsync(
        IServiceRegistrationTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        ServiceRegistrationEntities entities = CreateEntities(testCase, scope);
        await PrepareExistingQueueAsync(testCase, scope, entities.QueueName, cancellationToken);
        DeliveryRecorder<OrderPlaced> orderRecorder = new();
        DeliveryRecorder<ReportGenerated> reportRecorder = new();
        HostedServiceCounter hostedServiceCounter = new();
        List<SendOutcomeDto> sendOutcomes = [];

        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(
                testCase,
                scope,
                entities,
                orderRecorder,
                reportRecorder,
                hostedServiceCounter
            );
            await host.StartAsync(cancellationToken);
            sendOutcomes.AddRange(await SendAsync(host, testCase, cancellationToken));
            await WaitForDeliveriesAsync(
                testCase,
                hostedServiceCounter,
                orderRecorder,
                reportRecorder,
                cancellationToken
            );
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new ServiceRegistrationTestResult(
            testCase.TestCaseId,
            hostedServiceCounter.Count,
            await GetEntityNamesAsync(scope, cancellationToken),
            sendOutcomes,
            orderRecorder.GetDeliveries(),
            reportRecorder.GetDeliveries(),
            await GetRemainingMessagesAsync(scope, cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static ServiceRegistrationEntities CreateEntities(
        IServiceRegistrationTestCase testCase,
        TestCaseScope scope
    )
    {
        return new ServiceRegistrationEntities(
            scope.ConnectionString,
            scope.AdministrationConnectionString,
            scope.GetQueueName(testCase.QueueLogicalName),
            scope.GetTopicName(testCase.TopicLogicalName)
        );
    }

    private static async Task PrepareExistingQueueAsync(
        IServiceRegistrationTestCase testCase,
        TestCaseScope scope,
        string queueName,
        CancellationToken cancellationToken
    )
    {
        if (!testCase.QueueExistsBeforeStart)
        {
            return;
        }

        await scope.Inspector.CreateQueueAsync(queueName, cancellationToken);
    }

    private static IHost BuildHost(
        IServiceRegistrationTestCase testCase,
        TestCaseScope scope,
        ServiceRegistrationEntities entities,
        DeliveryRecorder<OrderPlaced> orderRecorder,
        DeliveryRecorder<ReportGenerated> reportRecorder,
        HostedServiceCounter hostedServiceCounter
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(orderRecorder);
                services.AddSingleton(reportRecorder);
                services.AddYetAnotherBusWrapper(builder => testCase.ConfigureFirstCall(builder, entities));
                services.AddYetAnotherBusWrapper(builder => testCase.ConfigureSecondCall(builder, entities));
                hostedServiceCounter.CountRegistrations(services);
            }
        );
    }

    private static async Task<List<SendOutcomeDto>> SendAsync(
        IHost host,
        IServiceRegistrationTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        List<SendOutcomeDto> sendOutcomes = [];
        foreach (OrderPlaced order in testCase.Orders)
        {
            IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
            sendOutcomes.Add(
                await SendOutcomeDto.CaptureAsync(() => sender.SendAsync(order, cancellationToken: cancellationToken))
            );
        }

        foreach (ReportGenerated report in testCase.Reports)
        {
            IMessageSender<ReportGenerated> sender =
                host.Services.GetRequiredService<IMessageSender<ReportGenerated>>();
            sendOutcomes.Add(
                await SendOutcomeDto.CaptureAsync(() => sender.SendAsync(report, cancellationToken: cancellationToken))
            );
        }

        return sendOutcomes;
    }

    private static async Task WaitForDeliveriesAsync(
        IServiceRegistrationTestCase testCase,
        HostedServiceCounter hostedServiceCounter,
        DeliveryRecorder<OrderPlaced> orderRecorder,
        DeliveryRecorder<ReportGenerated> reportRecorder,
        CancellationToken cancellationToken
    )
    {
        if (hostedServiceCounter.Count == 0)
        {
            return;
        }

        await orderRecorder.WaitForDeliveriesAsync(testCase.Orders.Count, DeliveryTimeout, cancellationToken);
        await reportRecorder.WaitForDeliveriesAsync(testCase.Reports.Count, DeliveryTimeout, cancellationToken);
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

    private static async Task<List<EntityMessagesDto>> GetRemainingMessagesAsync(
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<EntityMessagesDto> remainingMessages = [];
        foreach (string queueName in await scope.GetQueueNamesAsync(cancellationToken))
        {
            remainingMessages.Add(
                new EntityMessagesDto(queueName, await scope.Inspector.PeekQueueAsync(queueName, cancellationToken))
            );
        }

        foreach (string topicName in await scope.GetTopicNamesAsync(cancellationToken))
        {
            foreach (SubscriptionPropertiesDto subscription in await scope.Inspector.GetSubscriptionsAsync(
                         topicName,
                         cancellationToken
                     ))
            {
                List<PeekedMessageDto> messages = await scope.Inspector.PeekSubscriptionAsync(
                    topicName,
                    subscription.SubscriptionName,
                    cancellationToken
                );
                remainingMessages.Add(
                    new EntityMessagesDto($"{topicName}/{subscription.SubscriptionName}", messages)
                );
            }
        }

        return remainingMessages;
    }

    private sealed class HostedServiceCounter
    {
        public int Count { get; private set; }

        public void CountRegistrations(IServiceCollection services)
        {
            Count = services.Count(
                descriptor => descriptor.ServiceType == typeof(IHostedService)
                    && descriptor.ImplementationType == typeof(YetAnotherBusWrapperHostedService)
            );
        }
    }
}

internal record ServiceRegistrationTestResult(
    int TestCaseId,
    int HostedServiceRegistrations,
    List<string> EntitiesAfterRun,
    List<SendOutcomeDto> SendOutcomes,
    List<RecordedDelivery<OrderPlaced>> OrderDeliveries,
    List<RecordedDelivery<ReportGenerated>> ReportDeliveries,
    List<EntityMessagesDto> RemainingMessages,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
