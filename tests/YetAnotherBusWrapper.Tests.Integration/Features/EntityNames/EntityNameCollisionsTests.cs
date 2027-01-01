using System.Globalization;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames;

[Collection(EmulatorTestCollection4.CollectionName)]
public class EntityNameCollisionsTests
{
    private const string Feature = "name-collisions";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public EntityNameCollisionsTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task EntityNameCollisions_ShouldBeCheckedOnStart(IEntityNameCollisionsTestCase testCase)
    {
        EntityNameCollisionsTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<EntityNameCollisionsTestResult> RunAsync(
        IEntityNameCollisionsTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);

        bool started = false;
        List<string> entitiesAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope);
            await host.StartAsync(cancellationToken);
            started = true;
            entitiesAfterStart = await GetEntityNamesAsync(scope, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new EntityNameCollisionsTestResult(
            testCase.TestCaseId,
            started,
            entitiesAfterStart,
            await GetEntityNamesAsync(scope, cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(IEntityNameCollisionsTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, scope))
        );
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

internal record EntityNameCollisionsTestResult(
    int TestCaseId,
    bool Started,
    List<string> EntitiesAfterStart,
    List<string> EntitiesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
