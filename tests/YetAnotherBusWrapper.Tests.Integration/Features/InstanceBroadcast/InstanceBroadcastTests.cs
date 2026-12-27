using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast;

[Collection(EmulatorTestCollection3.CollectionName)]
public class InstanceBroadcastTests
{
    private const string Feature = "instance-broadcast";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public InstanceBroadcastTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task InstanceBroadcast_ShouldDeliverEachMessageToEveryRunningInstance(
        IInstanceBroadcastTestCase testCase
    )
    {
        InstanceBroadcastTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings).UseParameters(testCase.TestCaseId.ToString("D3"));
    }

    private async Task<InstanceBroadcastTestResult> RunAsync(
        IInstanceBroadcastTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        DeliveryRecorder<OrderPlaced> stoppedRecorder = new();
        DeliveryRecorder<OrderPlaced> runningRecorder = new();
        using IHost stoppedHost = BuildHost(testCase, scope, testCase.StoppedInstanceName, stoppedRecorder);
        using IHost runningHost = BuildHost(testCase, scope, testCase.RunningInstanceName, runningRecorder);

        await stoppedHost.StartAsync(cancellationToken);
        await runningHost.StartAsync(cancellationToken);
        List<string> entitiesAfterStart = await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken);
        await SendAsync(runningHost, testCase.MessageSentToBothInstances, cancellationToken);
        await stoppedRecorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);
        await runningRecorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);

        await stoppedHost.StopAsync(cancellationToken);
        List<string> entitiesAfterFirstStop = await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken);
        await SendAsync(runningHost, testCase.MessageSentAfterStop, cancellationToken);
        await runningRecorder.WaitForDeliveriesAsync(2, DeliveryTimeout, cancellationToken);

        await runningHost.StopAsync(cancellationToken);
        List<string> entitiesAfterSecondStop = await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken);

        return new InstanceBroadcastTestResult(
            testCase.TestCaseId,
            entitiesAfterStart,
            entitiesAfterFirstStop,
            entitiesAfterSecondStop,
            stoppedRecorder.GetDeliveries(),
            runningRecorder.GetDeliveries(),
            scope.Logs.GetLogs()
        );
    }

    private static IHost BuildHost(
        IInstanceBroadcastTestCase testCase,
        TestCaseScope scope,
        string instanceName,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        IInstanceNameProvider instanceNameProvider = Substitute.For<IInstanceNameProvider>();
        instanceNameProvider.GetInstanceName().Returns(instanceName);

        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.UseInstanceNameProvider(instanceNameProvider);
                        RegisterEntities(builder, testCase, scope);
                    }
                );
            }
        );
    }

    private static void RegisterEntities(
        YetAnotherBusWrapperBuilder builder,
        IInstanceBroadcastTestCase testCase,
        TestCaseScope scope
    )
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    options.CreateOnStartup = true;
                    options.FailStartupOnProvisioningError = true;
                }
            );
        builder.AddTopic<OrderPlaced>(
            testCase.TopicLogicalName,
            topic =>
            {
                topic.Options.Configure(
                    options => options.TopicName = scope.GetTopicName(testCase.TopicLogicalName)
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    testCase.SubscriptionLogicalName,
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.UseInstanceSuffix = true;
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
            }
        );
    }

    private static async Task SendAsync(IHost host, OrderPlaced message, CancellationToken cancellationToken)
    {
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        await sender.SendAsync(message, cancellationToken);
    }
}

internal record InstanceBroadcastTestResult(
    int TestCaseId,
    List<string> EntitiesAfterStart,
    List<string> EntitiesAfterFirstStop,
    List<string> EntitiesAfterSecondStop,
    List<RecordedDelivery<OrderPlaced>> StoppedInstanceDeliveries,
    List<RecordedDelivery<OrderPlaced>> RunningInstanceDeliveries,
    List<CapturedLogDto> Logs
);
