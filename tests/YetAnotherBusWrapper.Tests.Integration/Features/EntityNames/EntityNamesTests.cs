using System.Globalization;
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
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames;

[Collection(EmulatorTestCollection4.CollectionName)]
public class EntityNamesTests
{
    private const string Feature = "entity-names";
    private const string WebsiteInstanceIdVariable = "WEBSITE_INSTANCE_ID";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;

    public EntityNamesTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task EntityNames_ShouldUseResolvedQueueName(IEntityNamesTestCase testCase)
    {
        EntityNamesTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, BuildVerifySettings(testCase))
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private static VerifySettings BuildVerifySettings(IEntityNamesTestCase testCase)
    {
        VerifySettings settings = VerifySettingsBuilder.Build();
        if (testCase.InstanceNameProviderSource != InstanceNameProviderSource.Environment)
        {
            return settings;
        }

        string machineNameSuffix = SanitizeInstanceName(Environment.MachineName);
        settings.ScrubLinesWithReplace(line => line.Replace($"-{machineNameSuffix}", "-{MachineName}"));

        return settings;
    }

    private static string SanitizeInstanceName(string instanceName)
    {
        string withoutInvalidCharacters = new(
            instanceName.Where(character => char.IsAsciiLetterOrDigit(character) || character == '-').ToArray()
        );

        return withoutInvalidCharacters.Trim('-').ToLowerInvariant();
    }

    private async Task<EntityNamesTestResult> RunAsync(
        IEntityNamesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        if (testCase.InstanceNameProviderSource != InstanceNameProviderSource.Environment)
        {
            return await RunScenarioAsync(testCase, cancellationToken);
        }

        string? previousWebsiteInstanceId = Environment.GetEnvironmentVariable(WebsiteInstanceIdVariable);
        try
        {
            string? websiteInstanceId = string.IsNullOrEmpty(testCase.InstanceName) ? null : testCase.InstanceName;
            Environment.SetEnvironmentVariable(WebsiteInstanceIdVariable, websiteInstanceId);

            return await RunScenarioAsync(testCase, cancellationToken);
        }
        finally
        {
            Environment.SetEnvironmentVariable(WebsiteInstanceIdVariable, previousWebsiteInstanceId);
        }
    }

    private async Task<EntityNamesTestResult> RunScenarioAsync(
        IEntityNamesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        string configuredQueueName = scope.GetQueueName(testCase.QueueName);
        DeliveryRecorder<OrderPlaced> recorder = new();

        List<string> queueNamesAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, configuredQueueName, recorder);
            await host.StartAsync(cancellationToken);
            queueNamesAfterStart = await scope.GetQueueNamesAsync(cancellationToken);
            IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
            await sender.SendAsync(testCase.Message, cancellationToken: cancellationToken);
            await recorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        List<string> queueNamesAfterStop = await scope.GetQueueNamesAsync(cancellationToken);

        return new EntityNamesTestResult(
            testCase.TestCaseId,
            configuredQueueName,
            testCase.InstanceName,
            testCase.UseInstanceSuffix,
            queueNamesAfterStart,
            recorder.GetDeliveries().Select(delivery => delivery.Message).ToList(),
            queueNamesAfterStop,
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(
        IEntityNamesTestCase testCase,
        TestCaseScope scope,
        string configuredQueueName,
        DeliveryRecorder<OrderPlaced> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        ConfigureInstanceNameProvider(builder, testCase);
                        builder.AddNamespace().Configure(scope.ConfigureNamespace);
                        builder.AddQueue<OrderPlaced>(
                            testCase.QueueLogicalName,
                            queue =>
                            {
                                queue.Options.Configure(
                                    options =>
                                    {
                                        options.QueueName = configuredQueueName;
                                        options.UseInstanceSuffix = testCase.UseInstanceSuffix;
                                        testCase.ConfigureQueue(options);
                                    }
                                );
                                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
                            }
                        );
                    }
                );
            }
        );
    }

    private static void ConfigureInstanceNameProvider(
        YetAnotherBusWrapperBuilder builder,
        IEntityNamesTestCase testCase
    )
    {
        switch (testCase.InstanceNameProviderSource)
        {
            case InstanceNameProviderSource.Instance:
                IInstanceNameProvider instanceNameProvider = Substitute.For<IInstanceNameProvider>();
                instanceNameProvider.GetInstanceName().Returns(testCase.InstanceName);
                builder.UseInstanceNameProvider(instanceNameProvider);
                break;
            case InstanceNameProviderSource.Generic:
                builder.UseInstanceNameProvider<FixedInstanceNameProvider>();
                break;
            case InstanceNameProviderSource.Environment:
                builder.UseInstanceNameProvider<EnvironmentInstanceNameProvider>();
                break;
            default:
                throw new ArgumentOutOfRangeException(
                    nameof(testCase),
                    testCase.InstanceNameProviderSource,
                    $"Unknown instance name provider source in test case {testCase.TestCaseId}."
                );
        }
    }
}

internal record EntityNamesTestResult(
    int TestCaseId,
    string ConfiguredQueueName,
    string InstanceName,
    bool UseInstanceSuffix,
    List<string> QueueNamesAfterStart,
    List<OrderPlaced> DeliveredMessages,
    List<string> QueueNamesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
