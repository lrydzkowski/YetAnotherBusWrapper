using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Testcontainers.ServiceBus;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

public sealed class ServiceBusEmulatorFixture : IAsyncLifetime
{
    private const string EmulatorImage = "mcr.microsoft.com/azure-messaging/servicebus-emulator:2.0.1";
    private const int ReleasedPrefixesPerCleanup = 10;

    private readonly ServiceBusContainer _container = new ServiceBusBuilder(EmulatorImage)
        .WithAcceptLicenseAgreement(true)
        .Build();

    private readonly List<string> _releasedPrefixes = [];

    private ServiceBusAdministrationClient? _administrationClient;
    private ServiceBusClient? _client;

    public string ConnectionString => _container.GetConnectionString();

    public string AdministrationConnectionString => _container.GetHttpConnectionString();

    public EmulatorInspector Inspector =>
        new(
            _administrationClient ?? throw new InvalidOperationException("The emulator has not been started."),
            _client ?? throw new InvalidOperationException("The emulator has not been started.")
        );

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        _administrationClient = new ServiceBusAdministrationClient(AdministrationConnectionString);
        _client = new ServiceBusClient(_container.GetConnectionString());
    }

    public async Task ReleaseEntitiesAsync(string entityNamePrefix, CancellationToken cancellationToken)
    {
        _releasedPrefixes.Add($"{entityNamePrefix}-");
        if (_releasedPrefixes.Count < ReleasedPrefixesPerCleanup)
        {
            return;
        }

        await Inspector.DeleteEntitiesAsync(_releasedPrefixes, cancellationToken);
        _releasedPrefixes.Clear();
    }

    public async ValueTask DisposeAsync()
    {
        if (_client is not null)
        {
            await _client.DisposeAsync();
        }

        await _container.DisposeAsync();
    }
}
