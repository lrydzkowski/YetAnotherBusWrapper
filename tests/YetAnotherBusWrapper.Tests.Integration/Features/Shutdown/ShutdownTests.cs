using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown;

[Collection(EmulatorTestCollection5.CollectionName)]
public class ShutdownTests
{
    private const string Feature = "shutdown";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public ShutdownTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task Shutdown_ShouldStopEveryConsumerAndDeleteEntities(IShutdownTestCase testCase)
    {
        ShutdownTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<ShutdownTestResult> RunAsync(IShutdownTestCase testCase, CancellationToken cancellationToken)
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await using DeletionHoldingRelay? relay = testCase.HoldDeletions
            ? new DeletionHoldingRelay(scope.AdministrationConnectionString)
            : null;
        string administrationConnectionString =
            relay?.AdministrationConnectionString ?? scope.AdministrationConnectionString;
        string topicName = scope.GetTopicName(testCase.TopicLogicalName);
        BusyConsumerSignal billingSignal = new(testCase.ConsumerBusyDuration, testCase.ConsumerObservesCancellation);
        DeliveryRecorder<OrderPlaced> shippingRecorder = new();

        bool stopped = false;
        List<SubscriptionPropertiesDto> subscriptionsAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(
                testCase,
                scope,
                administrationConnectionString,
                topicName,
                billingSignal,
                shippingRecorder
            );
            await host.StartAsync(cancellationToken);
            subscriptionsAfterStart = await scope.Inspector.GetSubscriptionsAsync(topicName, cancellationToken);
            await SendAsync(host, testCase.Message, cancellationToken);
            await billingSignal.WaitUntilStartedAsync(DeliveryTimeout, cancellationToken);
            await shippingRecorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);
            await StopAsync(host, testCase.StopTimeout, cancellationToken);
            stopped = true;
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        bool consumerBusyAfterDispose = billingSignal.IsBusy;

        return new ShutdownTestResult(
            testCase.TestCaseId,
            stopped,
            consumerBusyAfterDispose,
            subscriptionsAfterStart,
            await scope.Inspector.GetSubscriptionsAsync(topicName, cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(
        IShutdownTestCase testCase,
        TestCaseScope scope,
        string administrationConnectionString,
        string topicName,
        BusyConsumerSignal billingSignal,
        DeliveryRecorder<OrderPlaced> shippingRecorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(billingSignal);
                services.AddKeyedSingleton(ShippingConsumer.RecorderKey, shippingRecorder);
                services.AddYetAnotherBusWrapper(
                    builder => RegisterEntities(
                        builder,
                        testCase,
                        scope,
                        administrationConnectionString,
                        topicName
                    )
                );
            }
        );
    }

    private static void RegisterEntities(
        YetAnotherBusWrapperBuilder builder,
        IShutdownTestCase testCase,
        TestCaseScope scope,
        string administrationConnectionString,
        string topicName
    )
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    options.AdministrationConnectionString = administrationConnectionString;
                }
            );
        builder.Shutdown.Configure(testCase.ConfigureShutdown);
        builder.AddTopic<OrderPlaced>(
            testCase.TopicLogicalName,
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = topicName;
                        testCase.ConfigureTopic(options);
                    }
                );
                topic.AddSubscription<BusyConsumer>(
                    testCase.BillingSubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => ConfigureSubscription(testCase, testCase.BillingSubscriptionName, options)
                    )
                );
                topic.AddSubscription<ShippingConsumer>(
                    testCase.ShippingSubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => ConfigureSubscription(testCase, testCase.ShippingSubscriptionName, options)
                    )
                );
            }
        );
    }

    private static void ConfigureSubscription(
        IShutdownTestCase testCase,
        string subscriptionName,
        SubscriptionOptions options
    )
    {
        options.SubscriptionName = subscriptionName;
        testCase.ConfigureSubscription(subscriptionName, options);
    }

    private static async Task SendAsync(IHost host, OrderPlaced message, CancellationToken cancellationToken)
    {
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        await sender.SendAsync(message, cancellationToken: cancellationToken);
    }

    private static async Task StopAsync(IHost host, TimeSpan stopTimeout, CancellationToken cancellationToken)
    {
        using CancellationTokenSource timeoutSource = new(stopTimeout);
        using CancellationTokenSource stopSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutSource.Token
        );
        await host.StopAsync(stopSource.Token);
    }
}

internal record ShutdownTestResult(
    int TestCaseId,
    bool Stopped,
    bool ConsumerBusyAfterDispose,
    List<SubscriptionPropertiesDto> SubscriptionsAfterStart,
    List<SubscriptionPropertiesDto> SubscriptionsAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
