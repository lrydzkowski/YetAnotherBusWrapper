# YetAnotherBusWrapper

YetAnotherBusWrapper connects ASP.NET Core applications to Azure Service Bus.
An application registers each namespace, queue, topic, and subscription once. It
then sends messages through a typed sender and receives them through a typed
consumer, and neither type depends on the Azure SDK. The library provisions
entities, starts and stops consumers, shares connections, and reports health.

The library never reads settings from `IConfiguration`,
`appsettings.json`, or environment variables. The host fills the library's
options in whatever way it wants.

## Contents

- [Packages](#packages)
- [Quick start](#quick-start)
- [Registration](#registration)
- [Authentication](#authentication)
- [Sending](#sending)
- [Consuming](#consuming)
- [Retries and the dead-letter queue](#retries-and-the-dead-letter-queue)
- [Provisioning](#provisioning)
- [Entity names and the instance suffix](#entity-names-and-the-instance-suffix)
- [Disabled entities](#disabled-entities)
- [Best-effort senders](#best-effort-senders)
- [Clients and lifecycle](#clients-and-lifecycle)
- [Health checks](#health-checks)
- [Per-instance broadcast subscriptions](#per-instance-broadcast-subscriptions)
- [Keeping core code independent of Service Bus](#keeping-core-code-independent-of-service-bus)
- [Sample application](#sample-application)
- [Load tests](#load-tests)
- [Test coverage](#test-coverage)
- [Secret scanning](#secret-scanning)
- [Releasing](#releasing)

## Packages

All packages target `net10.0`.

| Package | NuGet |
| --- | --- |
| [YetAnotherBusWrapper.Abstractions][nuget-abstractions] | [![NuGet][badge-abstractions]][nuget-abstractions] |
| [YetAnotherBusWrapper][nuget-main] | [![NuGet][badge-main]][nuget-main] |

- `YetAnotherBusWrapper.Abstractions`: the types application core code depends
  on: `IMessageSender<TMessage>`, `IMessageConsumer<TMessage>`,
  `MessageContext`, `DeadLetterException`, `SendOptions`, `SendResult`, and
  `SendStatus`. It has no Azure SDK reference.
- `YetAnotherBusWrapper`: registration, clients, senders, provisioning, hosted
  consumers, serialization, entity names, and health checks. It references
  `YetAnotherBusWrapper.Abstractions`.

The packages are published on [nuget.org](https://www.nuget.org/). Add them
with the .NET CLI:

```text
dotnet add package YetAnotherBusWrapper
dotnet add package YetAnotherBusWrapper.Abstractions
```

Installing `YetAnotherBusWrapper` also installs
`YetAnotherBusWrapper.Abstractions`. Add only
`YetAnotherBusWrapper.Abstractions` to projects that send or consume messages
but don't register entities.

[nuget-abstractions]: https://www.nuget.org/packages/YetAnotherBusWrapper.Abstractions/
[nuget-main]: https://www.nuget.org/packages/YetAnotherBusWrapper/
[badge-abstractions]: https://img.shields.io/nuget/v/YetAnotherBusWrapper.Abstractions.svg
[badge-main]: https://img.shields.io/nuget/v/YetAnotherBusWrapper.svg

## Quick start

The examples use these message types:

```csharp
public sealed record OrderPlaced(string OrderId, decimal Total);

public sealed record PriceChanged(string ProductId, decimal Price);
```

A consumer implements one method:

```csharp
using YetAnotherBusWrapper.Abstractions;

public sealed class OrderPlacedConsumer : IMessageConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedConsumer> _logger;

    public OrderPlacedConsumer(ILogger<OrderPlacedConsumer> logger)
    {
        _logger = logger;
    }

    public Task ConsumeAsync(
        OrderPlaced message,
        MessageContext context,
        CancellationToken cancellationToken
    )
    {
        _logger.LogInformation("Order {OrderId} placed", message.OrderId);

        return Task.CompletedTask;
    }
}
```

The host registers the namespace, the queue, and its consumer, and binds their
options from its own configuration:

```json
{
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://example.servicebus.windows.net/;...",
    "CreateOnStartup": true,
    "Orders": {
      "MaxDeliveryCount": 5,
      "Consumer": {
        "MaxConcurrentCalls": 4
      }
    }
  }
}
```

```csharp
using YetAnotherBusWrapper;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfigurationSection serviceBus = builder.Configuration.GetSection(
    "ServiceBus"
);

builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace().Bind(serviceBus);
    bus.AddQueue<OrderPlaced>("orders", queue =>
    {
        queue.Options.Bind(serviceBus.GetSection("Orders"));
        queue.AddConsumer<OrderPlacedConsumer>()
            .Bind(serviceBus.GetSection("Orders:Consumer"));
    });
});

WebApplication app = builder.Build();
app.Run();
```

The queue is named `orders` in the namespace, because the options don't set
another name.

Any class can now send an `OrderPlaced` message through
`IMessageSender<OrderPlaced>`, and `OrderPlacedConsumer` receives it.

## Registration

`AddYetAnotherBusWrapper` on the service collection is the single entry point.
Its callback receives a `YetAnotherBusWrapperBuilder`. Calling
`AddYetAnotherBusWrapper` more than once adds to the same registrations.

### Namespaces

`AddNamespace()` registers the default namespace, which holds the connection
settings and the [provisioning defaults](#provisioning) of its entities. Queues
and topics use it unless they choose another one:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace()
        .Configure(options => options.ConnectionString = connectionString);
    bus.AddQueue<OrderPlaced>("orders");
    bus.AddTopic<PriceChanged>("prices");
});
```

To work with more namespaces, register each one by name with
`AddNamespace(name)` and choose it with `UseNamespace(name)` on the queue or
topic:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace().Bind(serviceBus);
    bus.AddNamespace("billing")
        .Bind(builder.Configuration.GetSection("BillingServiceBus"));
    bus.AddQueue<OrderPlaced>("orders");
    bus.AddQueue<OrderPlaced>(
        "billing-orders",
        queue => queue.UseNamespace("billing")
    );
});
```

The name is used only in the application. It doesn't have to match the name of
the namespace in Azure. A subscription always uses the namespace of its topic.

Namespaces and entities can be registered in any order. An enabled entity whose
namespace isn't registered fails startup with a message that names the entity.
With [hosted services turned off](#clients-and-lifecycle), the error is thrown
when the client of the entity is first needed.

### Queues

`AddQueue<TMessage>(logicalEntityName)` registers a queue for a message type
under a logical entity name, and registers `IMessageSender<TMessage>` for
it. The logical entity name is the name the application uses to refer to the
queue. It is also the name of the queue in the namespace, unless `QueueName`
sets a different one.

A send-only queue needs nothing more:

```csharp
bus.AddQueue<OrderPlaced>("orders");
```

Pass a callback to set up the rest of the queue. The callback receives a
builder with these members:

- `Options`: the `OptionsBuilder<QueueOptions>` of the queue.
- `UseNamespace(name)`: chooses a [named namespace](#namespaces).
- `ConfigureMessage`: changes [outgoing
  messages](#message-id-session-id-and-application-properties).
- `ConfigureCreateOptions`: changes the options for
  [creating the queue](#provisioning).
- `AddConsumer<TConsumer>()`: registers the consumer of the queue and returns
  its `OptionsBuilder<QueueConsumerOptions>`. A queue has at most one consumer.

```csharp
bus.AddQueue<OrderPlaced>("orders", queue =>
{
    queue.Options.Configure(options => options.MaxDeliveryCount = 5);
    queue.AddConsumer<OrderPlacedConsumer>()
        .Configure(options => options.MaxConcurrentCalls = 4);
});
```

### Topics and subscriptions

`AddTopic<TMessage>(logicalEntityName)` registers a topic and its sender. The
name of the topic in the namespace is the logical entity name, unless
`TopicName` sets a different one. The callback receives a builder with
`Options`, `UseNamespace`, `ConfigureMessage`, and `ConfigureCreateOptions`,
which work as they do for a queue.

`AddSubscription<TConsumer>(name)` on that builder registers a consumer together
with its own subscription on the topic. Add several subscriptions to handle the
same message independently in several consumers:

```csharp
bus.AddTopic<PriceChanged>("prices", topic =>
{
    topic.Options.Bind(serviceBus.GetSection("Prices"));
    topic.AddSubscription<PriceCacheConsumer>("cache");
    topic.AddSubscription<PriceSearchIndexConsumer>(
        "search",
        subscription => subscription.Options.Bind(
            serviceBus.GetSection("Prices:Search")
        )
    );
});
```

The optional callback of `AddSubscription` receives a builder with `Options` and
`ConfigureCreateOptions`. The name of the subscription in the namespace is the
name passed to `AddSubscription`, unless `SubscriptionName` sets a different
one. The name passed to `AddSubscription` can't contain `/`.

A consumer must implement `IMessageConsumer<TMessage>` for the message type of
its queue or topic. Otherwise the code doesn't compile. A queue and its consumer
are registered in one place, and so are a topic and its subscriptions.

### Several entities per message type

A message type can be registered for any number of queues and topics. Each
queue or topic carries one message type. One consumer class can be registered on
several entities:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace("eu").Bind(serviceBus.GetSection("Eu"));
    bus.AddNamespace("us").Bind(serviceBus.GetSection("Us"));
    bus.AddTopic<PriceChanged>("prices-eu", topic =>
    {
        topic.UseNamespace("eu");
        topic.AddSubscription<PriceCacheConsumer>("cache");
    });
    bus.AddTopic<PriceChanged>("prices-us", topic =>
    {
        topic.UseNamespace("us");
        topic.AddSubscription<PriceCacheConsumer>("cache");
    });
});
```

The entities can be in the same namespace or, as here, in different ones. To
send to one of the entities, resolve its sender by key, as described in
[Keyed senders](#keyed-senders).

### Options

`AddNamespace` and `AddConsumer` return an `OptionsBuilder<T>`, and the queue,
topic, and subscription builders have one in `Options`, so the host decides
where values come from. Use `Configure`, `Bind`, `BindConfiguration`, `PostConfigure`,
or any other options builder method. Options are named options:

- The options of a queue, its consumer, or a topic use the logical entity name.
- The logical entity name of a subscription combines the topic's logical entity
  name and the name passed to `AddSubscription`, for example `prices/cache`.
- The options of a named namespace use the name passed to `AddNamespace`. The
  default namespace uses `Options.DefaultName`.

Options registered later override earlier ones, so a `Bind` after `Configure`
lets a configuration section override values set in code.

The library reads the options of namespaces and entities once, when the host
starts, and keeps them until the app stops. Configuration reloads, such as an
edited `appsettings.json`, are not applied. Restart the app to apply new options.

Each callback of these options runs once during a successful startup, or on first
use when the host isn't started. A credential or serializer created in a callback
is the instance the library uses.
`IOptionsMonitor<T>` returns the same instances for the options types of
namespaces and entities, and its `OnChange` listeners are never called.

To fill the options from environment variables, read them in your own code:

```csharp
bus.AddNamespace()
    .Configure(options =>
        options.ConnectionString = Environment.GetEnvironmentVariable(
            "ServiceBusConnection"
        )
    );
bus.AddQueue<OrderPlaced>(
    "orders",
    queue => queue.Options.Configure(options =>
        options.QueueName = Environment.GetEnvironmentVariable(
            "OrdersQueueName"
        )
    )
);
```

When the `OrdersQueueName` variable isn't set, `QueueName` stays null and the
logical entity name is used.

The callback passed to `AddYetAnotherBusWrapper` runs during registration, so it
has no service provider. To fill the options from registered services, use
`Configure<TDep>` or `PostConfigure<TDep>`. These run later and receive the
service:

```csharp
bus.AddNamespace()
    .Configure<IOptions<ConnectionStringsOptions>>(
        (options, connectionStrings) =>
            options.ConnectionString = connectionStrings.Value.ServiceBus
    );
```

A scoped service cannot be used as `TDep` directly.

Options are validated when the host starts. A namespace needs authentication
settings, as described in [Authentication](#authentication). `QueueName`,
`TopicName`, and `SubscriptionName` are optional, but a value that is set must
not be empty or whitespace. Entity names must also follow the rules in
[Entity names and the instance suffix](#entity-names-and-the-instance-suffix).
An invalid value fails startup with a message that names the namespace or the
logical entity name, and the option.

For disabled entities, including the subscriptions of a disabled topic, only
`DisabledHealthStatus` is validated. The consumer options of a disabled queue
aren't validated. Namespace options are validated only when at least one enabled
entity uses the namespace. An invalid namespace is reported once, however many
entities use it.

Numeric and time options are validated at the same time, including options
that the current setup does not use. A value outside its range fails startup
with a message that names the namespace or the logical entity name, the option,
and the allowed range:

- `MaxDeliveryCount`: at least `1`.
- `DuplicateDetectionWindow`: zero, or between 20 seconds and 7 days.
- `ClientRetry.MaxRetries`: between `0` and `100`.
- `ClientRetry.TryTimeout`: greater than zero and at most 1 hour.
- `ClientRetry.MaxDelay`: zero or more.
- `MaxConcurrentCalls` and `MaxConcurrentSessions`: at least `1`.
- `PrefetchCount`: zero or more.
- `MaxAutoLockRenewalDuration`: zero or more, or
  `Timeout.InfiniteTimeSpan`.
- `SessionIdleTimeout`: unset, or greater than zero.

Enum options are validated too. A value that the enum doesn't define fails
startup with a message that lists the allowed values:

- `TransportType` of a namespace: `AmqpTcp` or `AmqpWebSockets`.
- `HealthCheck` of a queue or subscription: `Existence` or `Peek`.
- `DisabledHealthStatus` of a queue, topic, or subscription: `Unhealthy`,
  `Degraded`, or `Healthy`.

`DisabledHealthStatus` is checked for disabled entities too, including a
subscription that is disabled through its topic. `HealthCheck` is checked only
while the entity is enabled.

When more than one registration fails validation, startup throws an
`AggregateException` that holds one `OptionsValidationException` for each
of them. An invalid topic doesn't hide the failures of its subscriptions, and an
invalid queue doesn't hide the failures of its consumer.

`NamespaceOptions`:

- `ConnectionString`: the connection string of the namespace. Set this or
  `FullyQualifiedNamespace`.
- `AdministrationConnectionString`: optional. When set, provisioning,
  deletion on shutdown, and existence health checks use it instead of
  `ConnectionString` or `Credential`. It can't be set together with
  `AdministrationCredential`.
- `FullyQualifiedNamespace`: the host name of the namespace, for example
  `example.servicebus.windows.net`. Set this or `ConnectionString`.
- `Credential`: the `TokenCredential` used with `FullyQualifiedNamespace`.
  It can't be bound from configuration. Set it in code.
- `AdministrationCredential`: optional. A `TokenCredential` that
  provisioning, deletion on shutdown, and existence health checks use with
  `FullyQualifiedNamespace` instead of `Credential`.
  It requires `FullyQualifiedNamespace`. It can't be bound from
  configuration. Set it in code.
- `CreateOnStartup` (default `false`): the default for the entities of the
  namespace. See [Provisioning](#provisioning).
- `FailStartupOnProvisioningError` (default `false`): the default for the
  entities of the namespace.
- `TransportType`: the Azure SDK enum `ServiceBusTransportType`, either
  `AmqpTcp` (default) or `AmqpWebSockets`. Use `AmqpWebSockets` when outbound
  port 5671 is blocked. It connects over port 443. It can be bound from
  configuration by name.
- `ClientRetry`: `MaxRetries` (default `2`), `TryTimeout` (default 10
  seconds), and `MaxDelay` (default 2 seconds).

`QueueOptions`:

- `Enabled` (default `true`).
- `QueueName` (default unset, which uses the logical entity name).
- `UseInstanceSuffix` (default `false`).
- `CreateOnStartup` (default unset, which uses the value of the namespace).
- `DeleteOnShutdown` (default `false`).
- `FailStartupOnProvisioningError` (default unset, which uses the value of the
  namespace).
- `MaxDeliveryCount` (default `10`). Applied when the library creates the
  queue.
- `DuplicateDetectionWindow` (default zero, which turns duplicate detection
  off). Applied when the library creates the queue.
- `BestEffort` (default `false`).
- `HealthCheck`: `Existence` (default) or `Peek`.
- `HealthCheckEnabled` (default `true`). Set it to `false` to leave the queue
  out of the health report. See [Health checks](#health-checks).
- `DisabledHealthStatus`: the `HealthStatus` that the health check reports while
  the queue is disabled, either `Healthy`, `Degraded` (default), or `Unhealthy`.
  It can be bound from configuration by name. See
  [Disabled entities](#disabled-entities).
- `MessageSerializer`: optional. The `IMessageSerializer` instance that the
  sender and consumers of this entity use instead of the application-wide one.
  It can't be bound from configuration. Set it in code, as described in
  [Serialization](#serialization).

`TopicOptions` has the same options as `QueueOptions`, with `TopicName`
instead of `QueueName`, and without `MaxDeliveryCount` and `HealthCheck`.
Subscriptions use the `MessageSerializer` of their topic. A topic health check
always checks existence. Setting `HealthCheckEnabled` to `false` on a topic
doesn't affect the health checks of its subscriptions.

`SubscriptionOptions`:

- `Enabled` (default `true`).
- `SubscriptionName` (default unset, which uses the name passed to
  `AddSubscription`).
- `UseInstanceSuffix` and `DeleteOnShutdown` (both default `false`).
- `CreateOnStartup` and `FailStartupOnProvisioningError` (both default unset,
  which uses the value of the topic's namespace, not of the topic).
- `MaxDeliveryCount` (default `10`). Applied when the library creates the
  subscription.
- `HealthCheck`: `Existence` (default) or `Peek`.
- `HealthCheckEnabled` (default `true`). Set it to `false` to leave the
  subscription out of the health report. See [Health checks](#health-checks).
- `DisabledHealthStatus`: the `HealthStatus` that the health check reports while
  the subscription is disabled, either `Healthy`, `Degraded` (default), or
  `Unhealthy`. It can be bound from configuration by name. A subscription
  disabled through its topic uses its own value. See
  [Disabled entities](#disabled-entities).
- The consumer processing options listed in
  [Processing options](#processing-options).

`QueueConsumerOptions`, returned by `AddConsumer`, holds the consumer
processing options for a queue consumer.

`ShutdownOptions`, configured through `bus.Shutdown`, applies to all consumers
and entities:

- `ConsumerStopTimeout` (default 15 seconds): how long shutdown waits for all
  consumers to stop.
- `EntityDeletionTimeout` (default 10 seconds): how long shutdown spends
  deleting all `DeleteOnShutdown` entities.

Each value must be greater than zero and at most one day, or
`Timeout.InfiniteTimeSpan` for no limit. See [Provisioning](#provisioning).

### Registration rules

A message type can have several queues and topics, and each queue or topic
carries one message type. These registrations throw
`InvalidOperationException` immediately, inside the
`AddYetAnotherBusWrapper` callback:

- A second default namespace, or a second namespace with the same name.
- A second queue with the logical entity name of a registered queue, or a
  second topic with the logical entity name of a registered topic.
- A queue and a topic with the same message type and the same logical entity
  name, because the name is the key of the sender. With different message
  types they can share a logical entity name if their entity names or
  namespaces differ.
- A second `AddConsumer` on one queue.
- A second `AddSubscription` with the same name on one topic.

The rules also apply across several `AddYetAnotherBusWrapper` calls.

A name with `/` passed to `AddSubscription` throws `ArgumentException`
immediately, also when `SubscriptionName` is set. The logical entity name of a
queue or topic can contain `/`, for example `sales/orders`.

Entity names come from the options, so they are checked when the host starts.
Startup fails with `InvalidOperationException` when two of these enabled
entities in the same registered namespace have the same entity name:

- A queue and a topic.
- Two queues.
- Two topics.
- Two subscriptions of one topic.

See
[Entity names and the instance suffix](#entity-names-and-the-instance-suffix).

### Serialization

Messages are serialized as JSON with System.Text.Json, using camelCase
property names and enums as strings. The content type is set to
`application/json`. Change the JSON settings once for all senders and
consumers:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.ConfigureJsonSerializerOptions(options =>
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    );
});
```

To use another format, implement `IMessageSerializer` and register it with
`bus.UseMessageSerializer<TSerializer>()`. The serializer is
registered as a singleton.

These settings apply to the whole application. To give one queue or topic its
own serializer, set `MessageSerializer` in its options. This queue writes enums
as integers while the other entities write strings:

```csharp
JsonSerializerOptions integerEnumOptions =
    JsonMessageSerializer.CreateDefaultOptions();
integerEnumOptions.Converters.Clear();

builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddQueue<OrderPlaced>(
        "orders",
        queue => queue.Options.Configure(options =>
            options.MessageSerializer = new JsonMessageSerializer(
                integerEnumOptions
            )
        )
    );
});
```

`JsonMessageSerializer.CreateDefaultOptions()` returns a new
`JsonSerializerOptions` with the library defaults on each call. The default
options have one converter, which writes enums as strings.

The sender, the queue consumer, and the consumers of a topic's subscriptions
use the serializer of their queue or topic. An entity's own serializer ignores
`ConfigureJsonSerializerOptions` and `UseMessageSerializer`, so a package can
keep its message format whatever the host configures. One instance handles
concurrent messages, so a custom serializer must be thread-safe. The library
doesn't dispose it.

## Authentication

The application connects to each registered namespace in one of two ways:

- With a connection string, set in `ConnectionString`.
- With Entra ID, by setting `FullyQualifiedNamespace` to the host name of
  the namespace and `Credential` to a `TokenCredential`, for example a
  managed identity.

All entities of the namespace use the same settings. To move one entity at a time
from a connection string to a credential, register the same Service Bus
namespace a second time under a name, and choose it with `UseNamespace` on the
entities that should use the credential.

The host creates the credential. The library depends only on the
`TokenCredential` type from `Azure.Core` and doesn't reference
`Azure.Identity`, so add that package to the host and pick the credential
type there, for example `ManagedIdentityCredential` in Azure,
`DefaultAzureCredential`, or `AzureCliCredential` on a development machine.

`Credential` can't be bound from configuration. Register one credential
instance in DI and forward it to the options with `Configure<TDep>`:

```csharp
builder.Services.AddSingleton<TokenCredential>(new DefaultAzureCredential());
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace()
        .Configure<TokenCredential>((options, credential) =>
        {
            options.FullyQualifiedNamespace = "example.servicebus.windows.net";
            options.Credential = credential;
        });
    bus.AddQueue<OrderPlaced>("orders");
});
```

`FullyQualifiedNamespace` is a plain string, so it can also come from
`Bind`.

Startup fails with a message that names the namespace and the option when a
namespace that an enabled entity uses:

- sets neither `ConnectionString` nor `FullyQualifiedNamespace`, or sets
  both;
- sets `FullyQualifiedNamespace` without `Credential`;
- sets `Credential` together with `ConnectionString`;
- sets a `FullyQualifiedNamespace` that contains `://` or `;`. The value
  must be a host name, not a URI or a connection string. The DNS suffix
  isn't checked, so sovereign clouds and custom domains work;
- sets `AdministrationCredential` without `FullyQualifiedNamespace`;
- sets both `AdministrationConnectionString` and
  `AdministrationCredential`.

The administration client, used for provisioning, deletion on shutdown,
and `Existence` health checks, connects with the first of these settings
that is set:

1. `AdministrationConnectionString`.
2. `FullyQualifiedNamespace` with `AdministrationCredential`.
3. The main settings of the namespace: `ConnectionString`, or
   `FullyQualifiedNamespace` with `Credential`.

`AdministrationCredential` lets provisioning use a different identity from
the runtime one. The runtime identity in `Credential` then needs only Data
Sender and Data Receiver, and only the administration identity needs Data
Owner. The host creates both credentials, for example two
`ManagedIdentityCredential` instances for two user-assigned identities, and
sets them on the namespace. In this example `runtimeCredential` and
`administrationCredential` hold those instances:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddNamespace()
        .Configure(options =>
        {
            options.FullyQualifiedNamespace = "example.servicebus.windows.net";
            options.Credential = runtimeCredential;
            options.AdministrationCredential = administrationCredential;
            options.CreateOnStartup = true;
        });
    bus.AddQueue<OrderPlaced>("orders");
});
```

Assign these built-in roles on the namespace, or on the entities, to the
identity behind each credential. Each role name starts with
`Azure Service Bus`, for example `Azure Service Bus Data Sender`.

| Role | Needed for |
| --- | --- |
| Data Sender | Sending |
| Data Receiver | Consuming and `Peek` health checks |
| Data Owner | Provisioning, deletion on shutdown, `Existence` health checks |

The identity in `Credential` needs Data Sender and Data Receiver. It also
needs Data Owner when it is used for administration, that is when neither
`AdministrationConnectionString` nor `AdministrationCredential` is set and
provisioning, `DeleteOnShutdown`, or `Existence` health checks are in use.
The identity in `AdministrationCredential` needs Data Owner.

## Sending

Inject `IMessageSender<TMessage>` and send a message:

```csharp
using YetAnotherBusWrapper.Abstractions;

public sealed class OrderService
{
    private readonly IMessageSender<OrderPlaced> _sender;

    public OrderService(IMessageSender<OrderPlaced> sender)
    {
        _sender = sender;
    }

    public async Task<string> PlaceAsync(
        string orderId,
        decimal total,
        CancellationToken cancellationToken
    )
    {
        SendResult result = await _sender.SendAsync(
            new OrderPlaced(orderId, total),
            cancellationToken
        );

        return result.MessageIds[0];
    }
}
```

To set [send options](#oversized-messages), pass a `SendOptions` instance between
the message and the cancellation token.

`SendResult` holds a `Status`, the IDs of the messages that were sent, and
the positions of [skipped oversized messages](#oversized-messages). By
default, a normal sender only returns `Sent`. The statuses are:

- `Sent`: every message was sent.
- `PartiallySent`: some messages were sent and some were too large. It is
  returned only when `SkipOversizedMessages` is on.
- `Skipped`: no message was sent, because every message was too large and
  `SkipOversizedMessages` is on, or because the entity of a [best-effort
  sender](#best-effort-senders) is disabled.
- `Failed`: a best-effort send failed. Some messages may already be sent.

Sending a null message, or a collection with a null element, throws
`ArgumentNullException` before any message is sent. Best-effort senders and
senders of disabled entities throw too.

### Keyed senders

Every sender is also registered as a keyed service. The key is the logical
entity name of its queue or topic. Use the key when a message type has
[several entities](#several-entities-per-message-type):

```csharp
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Abstractions;

public sealed class PriceUpdateService
{
    private readonly IMessageSender<PriceChanged> _euSender;
    private readonly IMessageSender<PriceChanged> _usSender;

    public PriceUpdateService(
        [FromKeyedServices("prices-eu")] IMessageSender<PriceChanged> euSender,
        [FromKeyedServices("prices-us")] IMessageSender<PriceChanged> usSender
    )
    {
        _euSender = euSender;
        _usSender = usSender;
    }

    public async Task PublishAsync(
        PriceChanged message,
        CancellationToken cancellationToken
    )
    {
        await _euSender.SendAsync(message, cancellationToken);
        await _usSender.SendAsync(message, cancellationToken);
    }
}
```

`GetRequiredKeyedService<IMessageSender<PriceChanged>>("prices-eu")` resolves
the same sender from a service provider.

While a message type has one queue or topic, `IMessageSender<TMessage>`
without a key is the same instance as the keyed sender. When it has several,
resolving the sender without a key throws `InvalidOperationException` with the
message type and the available keys. The error appears when the sender is
resolved, not when the host starts, so adding a second entity breaks code that
injects the sender without a key.

### Collections

Pass an `IReadOnlyCollection<TMessage>` to send several messages in one
call. Messages are added to a batch until it is full. The batch is sent,
and the remaining messages continue in a new batch. A message that doesn't
fit into an empty batch throws `InvalidOperationException` with the
message's position in the collection. A best-effort sender returns
`Failed` instead. To send the rest, [skip oversized
messages](#oversized-messages).

A send split into several batches is not atomic. If a later batch fails,
the batches sent before it stay sent.

### Oversized messages

Set `SendOptions.SkipOversizedMessages` to skip messages that don't fit into
an empty batch and send the rest in their original order. The default is
`false`:

```csharp
SendResult result = await _sender.SendAsync(
    messages,
    new SendOptions { SkipOversizedMessages = true },
    cancellationToken
);
foreach (int index in result.OversizedMessageIndexes)
{
    await _rejectedReports.SaveAsync(messages[index], cancellationToken);
}
```

`OversizedMessageIndexes` holds the zero-based positions of the skipped
messages in the collection. `MessageIds` holds only the IDs of the sent
messages, so its positions don't match the collection when a message is
skipped. Each skipped message is logged as `Error` with its message ID,
index, and logical entity name.

The status is `PartiallySent` when some messages were skipped and `Skipped`
when all of them were. If a best-effort send fails for another reason, the
status is `Failed`, and `OversizedMessageIndexes` holds the positions found
before the failure. A normal sender throws, so the skipped positions are only
in the log.

The option also works when you send a single message. An oversized message
then returns `Skipped` with an empty `MessageIds`.

### Scheduled enqueue

`SendOptions.ScheduledEnqueueTime` schedules every message in the call.
Service Bus delivers them when they are due:

```csharp
await _sender.SendAsync(
    message,
    new SendOptions
    {
        ScheduledEnqueueTime = _timeProvider.GetUtcNow().AddHours(1)
    },
    cancellationToken
);
```

### Message ID, session ID, and application properties

`ConfigureMessage` on the queue or topic builder takes an action that receives
the outgoing `ServiceBusMessage` and the message object. It runs after
serialization, on every message, so call sites don't have to set these
values:

```csharp
using YetAnotherBusWrapper.Sending;

bus.AddTopic<PriceChanged>(
    "prices",
    topic => topic.ConfigureMessage((serviceBusMessage, message) =>
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(
            $"{message.ProductId}-{message.Price}"
        );
        serviceBusMessage.ApplicationProperties["productId"] =
            message.ProductId;
    })
);
```

When `ConfigureMessage` leaves the message ID empty, the sender sets a new
GUID.

Use `MessageIdBuilder.FromContent` to build message IDs from content for
duplicate detection. It lowercases the content first, so `Order-1` and `order-1`
give the same ID. Any other difference, including separators, gives a different
ID:

- Content of up to 128 characters, the Service Bus limit for message IDs, is
  returned in lowercase.
- Longer content returns the lowercase hex SHA-256 hash of the UTF-8 bytes of
  the lowercase content.
- Null, empty, or whitespace-only content returns a new GUID, so duplicate
  detection doesn't drop the message.

## Consuming

A consumer implements `IMessageConsumer<TMessage>.ConsumeAsync`. It
receives the deserialized message and a `MessageContext` with:

- `MessageId`, which is null when the message has no ID. The library's sender
  always sets one, but another sender may not.
- `CorrelationId`
- `DeliveryCount`
- `SessionId`
- `EnqueuedTime`
- `ApplicationProperties`

Consumers are registered as scoped services. Each message is handled in
its own dependency injection scope, so scoped services such as database
contexts are not shared between messages. When `ConsumeAsync` returns
normally, the message is completed and removed from the entity. When it
throws, the message is retried, unless the exception is a
`DeadLetterException`, which moves the message to the dead-letter queue at
once. See
[Retries and the dead-letter queue](#retries-and-the-dead-letter-queue).

The cancellation token passed to `ConsumeAsync` is cancelled in two cases:

- The host is stopping. See [Provisioning](#provisioning) for the shutdown
  timeouts.
- The message lock, or the session lock for a session consumer, is lost.
  Service Bus can then deliver the message again, and another process may
  already be handling it.

Pass the token to the calls the consumer makes, so that it stops working on a
message it no longer holds. A consumer that ignores the token keeps running,
but its message can't be completed and is delivered again.

The library renews the lock for up to `MaxAutoLockRenewalDuration`. A consumer
that runs longer loses the lock when the last renewal expires, and its token is
cancelled. Set the option to more than the longest time a consumer needs.

### Processing options

Queue consumer options and subscription options both have these processing
options:

- `MaxConcurrentCalls` (default `1`). Not used with sessions.
- `PrefetchCount` (default `0`).
- `MaxAutoLockRenewalDuration` (default 5 minutes). `TimeSpan.Zero` turns
  lock renewal off. A consumer that runs longer can be cancelled, because its
  lock is lost.
- `SessionsEnabled` (default `false`).
- `MaxConcurrentSessions` (default `8`). Used only with sessions.
- `SessionIdleTimeout` (default unset, which uses the Azure SDK default).
  Used only with sessions.

### Sessions

Set `SessionsEnabled` to handle the messages of one session in order. The
queue or subscription must require sessions, and every message needs a
session ID. Set the session ID in `ConfigureMessage`. When the library
creates the queue or subscription, it sets `RequiresSession` from
`SessionsEnabled`, before it runs the create-options callback. An entity
that already exists is left unchanged, so it must already require sessions.

```csharp
bus.AddQueue<OrderPlaced>("orders", queue =>
{
    queue.ConfigureMessage((serviceBusMessage, message) =>
        serviceBusMessage.SessionId = message.OrderId
    );
    queue.AddConsumer<OrderPlacedConsumer>()
        .Configure(options =>
        {
            options.SessionsEnabled = true;
            options.MaxConcurrentSessions = 4;
            options.SessionIdleTimeout = TimeSpan.FromSeconds(30);
        });
});
```

### Correlation ID and logging

Every received message gets a correlation ID: the message's own
`CorrelationId` when it is set, and a new GUID otherwise. The library
opens a logging scope with the correlation ID, message ID, logical entity
name, and delivery count, so every log written while the message is
handled can be found together. Consumer exceptions are logged once, in
that scope. They are logged as `Error`, except for a `DeadLetterException`,
which is covered in
[Retries and the dead-letter queue](#retries-and-the-dead-letter-queue).
A consumer cancelled while the processor stops is logged at `Information`
instead of `Error`. A lost message lock or session lock is logged once as
`Warning` with the message ID and the logical entity name, and a consumer
cancelled by it isn't logged again. A failure to create or dispose the
dependency injection scope of a message is logged as `Error` with the message ID
and the logical entity name. Other errors reported by the Service Bus processor,
such as connection problems, are logged with the logical entity name.

## Retries and the dead-letter queue

A failed message is retried, unless the consumer or serializer throws
`DeadLetterException`. For every other exception:

1. When a consumer or serializer throws, the library logs the exception, and
   the message goes back to the entity without being completed.
2. Service Bus delivers the message again, and `MessageContext.DeliveryCount`
   increases by one.
3. When the delivery count reaches the entity's max delivery count, Service
   Bus moves the message to the dead-letter queue with the reason
   `MaxDeliveryCountExceeded`.

To give up on a message at once, throw `DeadLetterException` from
`YetAnotherBusWrapper.Abstractions` with a reason and an optional
description:

```csharp
public async Task ConsumeAsync(
    OrderPlaced message,
    MessageContext context,
    CancellationToken cancellationToken
)
{
    if (message.Total <= 0)
    {
        throw new DeadLetterException(
            "InvalidOrder",
            "The total must be greater than zero."
        );
    }

    await _orderRepository.SaveAsync(message, cancellationToken);
}
```

The library moves the message to the dead-letter queue with that reason and
description, even when the processor is stopping. It then logs one `Warning`
with the message ID, the logical entity name, the reason, the description, and
the exception. The consumer isn't logged as failed. These rules apply:

- The reason and description are cut to 4,096 characters each.
- Only a directly thrown `DeadLetterException` counts. When it is the inner
  exception of another exception, the message is retried.
- The library doesn't copy other exception text to the message. The reason and
  description appear in the log and on the dead-lettered message, so don't put
  sensitive data in them.
- If dead-lettering fails, for example because the message lock was lost, the
  library logs an `Error` with the reason and the dead-lettering failure instead
  of the warning, and Service Bus delivers the message again. A
  `DeadLetterException` from the consumer is then logged as a consumer failure.

The built-in JSON serializer throws `DeadLetterException` with the reason
`DeserializationFailed` when a body is empty, null, or malformed, so these
messages are not retried. When a custom `IMessageSerializer` throws, the
message is retried, unless it throws `DeadLetterException`. Every
deserialization failure is logged as `Error`. When the serializer throws
`DeadLetterException`, the dead-letter warning follows that error.

When the dependency injection scope of a message can't be created or
disposed, for example because a scoped service throws in `Dispose`, the
library logs the error and the message is retried. This also happens when the
consumer succeeded, because disposal may save work. A message that was
already dead-lettered stays in the dead-letter queue.

The max delivery count decides how many times a failing message is
retried, so choose it for each entity. `MaxDeliveryCount` on queue and
subscription options defaults to `10`, and it is applied only when the
library creates the entity. For an entity that already exists, the value
set on the entity in Service Bus applies. With `MaxDeliveryCount` set to
`1`, the first failure moves the message to the dead-letter queue.

Retries happen immediately, so a consumer that fails because a dependency
is down can use up all deliveries within seconds. Consumers should also be
idempotent, because a message is delivered again when the consumer
succeeds but completing the message fails.

## Provisioning

Provisioning is off by default. Set `CreateOnStartup` on a namespace to create
all its enabled queues, topics, and subscriptions when the host starts. An entity
can override the namespace in either direction with its own `CreateOnStartup`:

```csharp
bus.AddNamespace()
    .Bind(serviceBus)
    .Configure(options => options.CreateOnStartup = true);
bus.AddQueue<OrderPlaced>("orders");
bus.AddTopic<PriceChanged>(
    "prices",
    topic => topic.Options.Configure(options => options.CreateOnStartup = false)
);
```

A subscription takes the default from the namespace of its topic, not from the
topic. In the example, a subscription on `prices` would still be created.

Queues and topics are created first, then subscriptions. Consumers start after
provisioning. An entity that already exists is left unchanged and counts as
success, so restarts are safe.

The library builds the create options from `MaxDeliveryCount` and
`DuplicateDetectionWindow`. A window greater than zero turns on duplicate
detection, so Service Bus drops repeated messages with the same message ID
within the window. For any other property, use `ConfigureCreateOptions` on the
queue, topic, or subscription builder. It changes the create options before the
entity is created:

```csharp
bus.AddQueue<OrderPlaced>(
    "orders",
    queue => queue.ConfigureCreateOptions(options =>
    {
        options.LockDuration = TimeSpan.FromMinutes(1);
        options.DefaultMessageTimeToLive = TimeSpan.FromDays(7);
    })
);
bus.AddTopic<PriceChanged>("prices", topic =>
{
    topic.ConfigureCreateOptions(options => options.MaxSizeInMegabytes = 2048);
    topic.AddSubscription<PriceCacheConsumer>(
        "cache",
        subscription => subscription.ConfigureCreateOptions(options =>
            options.DeadLetteringOnMessageExpiration = true
        )
    );
});
```

By default, a provisioning failure is logged and startup continues, so an
application with only send and listen rights still runs. Set
`FailStartupOnProvisioningError` on a namespace to make a provisioning failure
of any of its entities stop startup. An entity can override this value too.
A timeout counts as a provisioning failure. If startup is cancelled during
provisioning, the host never starts, whatever the setting is.

When the host stops, all consumers stop in parallel first and close their
receivers. Then the library deletes the entities whose options set
`DeleteOnShutdown`, subscriptions first. This option exists only on entities,
so one namespace setting can't delete every entity. Deletion also runs when a
consumer fails to stop. Neither stopping consumers nor deletion observes the
shutdown token, so both still run when the host shutdown timeout has elapsed,
even if it elapsed before the library started to stop. Deletion failures are
logged and never stop shutdown.

`ShutdownOptions` limits both steps instead:

```csharp
bus.Shutdown.Configure(options =>
{
    options.ConsumerStopTimeout = TimeSpan.FromSeconds(30);
    options.EntityDeletionTimeout = TimeSpan.FromSeconds(10);
});
```

The cancellation token of a consumer is cancelled as soon as shutdown starts.
If a consumer is still running after `ConsumerStopTimeout`, the library logs a
warning, deletes the entities, and then throws a `TimeoutException` from the
stop of the hosted service. The consumer keeps running in the background until
it finishes or the process exits, and its message may be delivered again.
Entities not deleted within `EntityDeletionTimeout` are logged as deletion
failures and can stay in the namespace. An entity logged as a deletion failure
may still have been deleted, because Service Bus can complete a request that the
library has already cancelled. Keep the sum of both timeouts below the time your
platform allows before it kills the process.

If startup fails after provisioning has begun, the library stops the
consumers it started and deletes the `DeleteOnShutdown` entities before it
rethrows the startup error. The same timeouts apply. If this rollback fails,
the library logs the rollback failure and still rethrows the startup error.

## Entity names and the instance suffix

The entity name in the namespace is built from the configured name (`QueueName`,
`TopicName`, or `SubscriptionName`). When that option isn't set, the logical
entity name is used instead. For a subscription, this is the name passed to
`AddSubscription`, without the topic part. The library uses the name exactly as
written, including its case, so `orders.v2` and `sales/orders` connect to the
entities with these names.

Configured names and default names follow the same rules:

- The name of a queue or topic has at most 260 characters. It contains only
  ASCII letters, digits, periods, hyphens, underscores, and slashes.
- The name of a subscription has at most 50 characters. It contains the same
  characters except slashes.
- The first and last characters are ASCII letters or digits.

A name of an enabled entity that breaks a rule fails startup with
`OptionsValidationException`. The message contains the logical entity name, the
option, and the broken rule. When the name comes from the logical entity name,
the message says so. Set `QueueName`, `TopicName`, or `SubscriptionName` to use
a different name.

When `UseInstanceSuffix` is set, `-` and the instance suffix are added:

1. Every character except ASCII letters, digits, and hyphens is removed from the
   instance suffix, leading and trailing hyphens are trimmed, and the rest is
   lowercased. An instance suffix with no letters or digits left fails startup
   with `InvalidOperationException`.
2. When the full name is longer than the limit, an instance suffix longer than
   16 characters is replaced with the first 16 hex characters of its SHA-256
   hash. If the name is still too long, the configured part is cut, and hyphens,
   periods, underscores, and slashes left at its end are trimmed. The library
   logs a warning with the full and the changed name.

Queues and topics in one Service Bus namespace share one set of names, so each
of them needs its own entity name. Each subscription needs its own entity name
within its topic. Different logical entity names can still produce the same
entity name, for example two long subscription names that are cut to make room
for the instance suffix.

Before provisioning, the library compares the entity names, including instance
suffixes, and ignores case. For a subscription, it compares the topic and
subscription names together, for example `prices-test/cache`. If two enabled
entities in the same registered namespace have the same entity name, startup
fails with `InvalidOperationException`. The message contains the kind and the
logical entity name of both entities, the entity name, and the namespace. Set a
different `QueueName`, `TopicName`, or `SubscriptionName` to fix it.

Disabled entities and subscriptions of a disabled topic aren't checked. Entities
in different registered namespaces aren't compared, even when both namespaces use
the same connection.

### Choosing the instance suffix

By default, the instance suffix is a random value of 16 lowercase hex characters.
It is generated once per host, and all entities of the host that set
`UseInstanceSuffix` share it. Two processes that overlap during a restart
therefore have different entities. They don't compete for messages, and the old
process doesn't delete an entity that the new one uses.

The default has these effects:

- Each restart gives a suffixed queue a new name. Messages left in the old queue
  aren't consumed. `DeleteOnShutdown` and `AutoDeleteOnIdle` delete the queue
  together with its messages.
- A process that crashes, or that stops without `DeleteOnShutdown`, leaves its
  entities behind. Set `AutoDeleteOnIdle` with `ConfigureCreateOptions` to remove
  them. The library logs a warning when it creates an entity with a random suffix
  and without `AutoDeleteOnIdle`.
- Suffixed entities can't be created in advance, so they need `CreateOnStartup`.
  The library logs a warning at startup for each enabled entity with a random
  suffix that it doesn't create because `CreateOnStartup` is off.

To keep the same name across restarts, for example for a per-instance queue that
must keep its messages, use `EnvironmentInstanceNameProvider`:

```csharp
using YetAnotherBusWrapper.Naming;

builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.UseInstanceNameProvider<EnvironmentInstanceNameProvider>();
});
```

It uses the lowercased, trimmed `WEBSITE_INSTANCE_ID` environment variable when
App Service sets it, and the lowercased machine name otherwise. In a container,
the machine name can change when the container is replaced. With this provider,
processes of one application that run at the same time on one machine share their
entities.

To take the name from somewhere else, write your own `IInstanceNameProvider`:

```csharp
using YetAnotherBusWrapper.Naming;

public sealed class PodNameProvider : IInstanceNameProvider
{
    public string GetInstanceName()
    {
        return Environment.GetEnvironmentVariable("POD_NAME") ?? "local";
    }
}

builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.UseInstanceNameProvider<PodNameProvider>();
});
```

`UseInstanceNameProvider` also has an overload that takes an instance. The
provider applies to the whole application, and the library doesn't log the
`AutoDeleteOnIdle` and `CreateOnStartup` warnings for it, because its names may
be stable.

### Startup log

Before provisioning, the library logs one `Information` message for each enabled
entity with its logical entity name, entity name, and namespace. Check these
messages to see which entities the application uses:

```text
Queue 'orders' (entity name 'orders') uses the default namespace
Topic 'prices' (entity name 'prices-test') uses namespace 'eu'
```

For a subscription, the entity name also contains the topic, for example
`prices-test/cache`.

## Disabled entities

Set `Enabled` to `false` to deploy an application to an environment where
an entity doesn't exist. A disabled entity:

- is not provisioned or deleted,
- has no consumer running,
- skips options validation, except for `DisabledHealthStatus`,
- reports `DisabledHealthStatus` from its health check, `Degraded` by default.

A subscription counts as disabled when its topic is disabled, so setting
`Enabled` to `false` on a topic also disables all of its subscriptions.

When all entities of a namespace are disabled, its options aren't validated, so
its connection string can be empty. The `Configure` callbacks of the namespace
still run, so they must not fail when settings are missing.

Set `DisabledHealthStatus` to `Healthy` when an entity is disabled on purpose
and must not degrade the overall health status:

```json
{
  "Enabled": false,
  "DisabledHealthStatus": "Healthy"
}
```

Each subscription uses its own `DisabledHealthStatus`, also when it is disabled
through its topic. The option has no effect on enabled entities.

Sending to a disabled entity throws `InvalidOperationException` that names
the logical entity name, unless the sender is best-effort.

## Best-effort senders

Set `BestEffort` on queue or topic options to make its sender best-effort.
Use it for optional messages, such as notifications, that must not break
the main operation. Best-effort senders implement the same
`IMessageSender<TMessage>`, so switching doesn't change core code.

- Sending to a disabled entity logs it and returns `SendStatus.Skipped`.
- A send failure is logged and returns `SendStatus.Failed` with the IDs of
  the messages already sent. This includes timeouts. Cancelling the token
  passed to `SendAsync` still throws `OperationCanceledException`.

```csharp
SendResult result = await _sender.SendAsync(
    message,
    cancellationToken
);
if (result.Status != SendStatus.Sent)
{
    _logger.LogInformation("Notification not sent: {Status}", result.Status);
}
```

## Clients and lifecycle

Each registered namespace has at most one `ServiceBusClient` and one
administration client, and all its entities share them. Both are created when
first needed. An application therefore opens one Service Bus connection for each
registered namespace it uses.

Both clients use the `ClientRetry` options of the namespace. The
administration client applies `MaxRetries`, `MaxDelay`, and `TryTimeout` to
each HTTP request it sends for provisioning and existence health checks.

`TransportType` sets how the `ServiceBusClient` connects for sending,
receiving, and `Peek` health checks. The administration client always uses HTTP.
The Service Bus emulator doesn't support `AmqpWebSockets`.

When some entities need another transport type or retry policy, register the same
Service Bus namespace under two names. Each registration has its own clients, so
this opens two connections:

```csharp
bus.AddNamespace().Bind(serviceBus);
bus.AddNamespace("web-sockets")
    .Bind(serviceBus)
    .Configure(options =>
        options.TransportType = ServiceBusTransportType.AmqpWebSockets
    );
bus.AddQueue<OrderPlaced>("orders");
bus.AddTopic<PriceChanged>(
    "prices",
    topic => topic.UseNamespace("web-sockets")
);
```

The library adds one hosted service. It provisions entities and starts
consumers when the host starts, and stops consumers and deletes entities
when the host stops. Starting and stopping more than once is safe.
Processors are closed when the host stops. Clients are disposed when the host
is disposed.
A service provider built with `BuildServiceProvider()` can also be disposed
synchronously, but `DisposeAsync()` is preferred because synchronous disposal
blocks while the Service Bus connections close.

Tools that build the service container without running the application,
such as OpenAPI document generation, can turn off the hosted service.
Nothing is provisioned and no consumer starts:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.DisableHostedServices();
});
```

## Health checks

Add one health check per registered queue, topic, and subscription, except
entities with `HealthCheckEnabled` set to `false`:

```csharp
builder.Services.AddHealthChecks().AddYetAnotherBusWrapper();

WebApplication app = builder.Build();
app.MapHealthChecks("/health");
```

Checks are named `yetanotherbuswrapper-<kind>-<logical entity name>`, for
example `yetanotherbuswrapper-queue-orders` and
`yetanotherbuswrapper-subscription-prices/cache`.

- `HealthCheckKind.Existence` (default) checks that the entity exists,
  using the administration client. It needs manage rights.
- `HealthCheckKind.Peek` peeks one message from a queue or subscription.
  It works with listen rights.
- A disabled entity reports its `DisabledHealthStatus`, which is `Degraded` by
  default, with a description that says it is disabled.
- A missing entity reports `Unhealthy` with a description that names the
  entity.
- A check that throws reports `Unhealthy` with the exception message.

A topic can't be peeked, so its health check always needs manage rights. When
the connection string has only listen rights, turn the topic check off and use
`Peek` on the subscription:

```csharp
bus.AddTopic<PriceChanged>(
    "prices",
    topic =>
    {
        topic.Options.Configure(options => options.HealthCheckEnabled = false);
        topic.AddSubscription<PriceChangedConsumer>(
            "cache",
            subscription => subscription.Options.Configure(options =>
                options.HealthCheck = HealthCheckKind.Peek
            )
        );
    }
);
```

The report then has no entry for the topic. The subscription check reports
`Unhealthy` when the topic or the subscription doesn't exist.

## Per-instance broadcast subscriptions

To invalidate an in-memory cache on every running instance, each instance
needs its own subscription on a shared topic. The library has no dedicated
API for this. Combine these options on the subscription:

- `UseInstanceSuffix` gives each process its own subscription name, also when two
  processes of one instance overlap during a restart.
- `AutoDeleteOnIdle`, set through `ConfigureCreateOptions`, removes
  subscriptions of processes that stopped without a clean shutdown. Service
  Bus requires at least 5 minutes.
- `CreateOnStartup`, set here or on the namespace, creates the subscription when
  the process starts.
- `DeleteOnShutdown` deletes it when the process stops cleanly.

When several applications share the topic, put the application name in the
message, and let each consumer ignore messages meant for other
applications:

```csharp
public sealed record CacheInvalidated(string ApplicationName, string Key);
```

```csharp
bus.AddTopic<CacheInvalidated>(
    "cache-invalidation",
    topic => topic.AddSubscription<CacheInvalidatedConsumer>(
        "app-name",
        subscription =>
        {
            subscription.Options.Configure(options =>
            {
                options.UseInstanceSuffix = true;
                options.CreateOnStartup = true;
                options.DeleteOnShutdown = true;
            });
            subscription.ConfigureCreateOptions(options =>
                options.AutoDeleteOnIdle = TimeSpan.FromHours(1)
            );
        }
    )
);
```

```csharp
using Microsoft.Extensions.Caching.Memory;
using YetAnotherBusWrapper.Abstractions;

public sealed class CacheInvalidatedConsumer
    : IMessageConsumer<CacheInvalidated>
{
    private const string ApplicationName = "app-name";

    private readonly IMemoryCache _cache;

    public CacheInvalidatedConsumer(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task ConsumeAsync(
        CacheInvalidated message,
        MessageContext context,
        CancellationToken cancellationToken
    )
    {
        if (message.ApplicationName != ApplicationName)
        {
            return Task.CompletedTask;
        }

        _cache.Remove(message.Key);

        return Task.CompletedTask;
    }
}
```

A new process starts with an empty cache, so it doesn't need the messages sent
before it started.

Subscription names have at most 50 characters, and the default suffix with its
hyphen takes 17 of them. A configured name longer than 33 characters is cut. Keep
the subscription name short to keep the whole name readable.

## Keeping core code independent of Service Bus

Application core code can reference only `YetAnotherBusWrapper.Abstractions`.
It depends on `IMessageSender<TMessage>` and implements
`IMessageConsumer<TMessage>`, and it doesn't see Azure SDK types. The host
project references `YetAnotherBusWrapper` and registers the namespaces and
entities.

When core code shouldn't know about messaging at all, define a port in the
core project and implement it in the host project with
`IMessageSender<TMessage>`:

```csharp
public interface IOrderNotifier
{
    Task NotifyOrderPlacedAsync(
        string orderId,
        decimal total,
        CancellationToken cancellationToken
    );
}
```

```csharp
using YetAnotherBusWrapper.Abstractions;

public sealed class ServiceBusOrderNotifier : IOrderNotifier
{
    private readonly IMessageSender<OrderPlaced> _sender;

    public ServiceBusOrderNotifier(IMessageSender<OrderPlaced> sender)
    {
        _sender = sender;
    }

    public async Task NotifyOrderPlacedAsync(
        string orderId,
        decimal total,
        CancellationToken cancellationToken
    )
    {
        await _sender.SendAsync(
            new OrderPlaced(orderId, total),
            cancellationToken
        );
    }
}
```

```csharp
builder.Services.AddSingleton<IOrderNotifier, ServiceBusOrderNotifier>();
```

Senders are singletons, so the port implementation can be a singleton too.

## Sample application

`samples/` contains an ASP.NET Core application that demonstrates the main
features against real Service Bus namespaces, with one HTTP endpoint per
scenario. See [samples/README.md](samples/README.md) for the list of
scenarios.

## Load tests

`load-tests/` contains applications, Azure infrastructure and k6 tests that
measure how the library behaves under load. See
[load-tests/README.md](load-tests/README.md).

## Test coverage

The integration tests start the Service Bus emulator in Docker, so Docker must
be running. Install
[ReportGenerator](https://github.com/danielpalme/ReportGenerator) once:

```powershell
dotnet tool install -g dotnet-reportgenerator-globaltool --version 5.6.4
```

Run the tests with coverage, create an HTML report, and open it. Run these
commands in PowerShell from the repository root:

```powershell
dotnet test `
  --solution YetAnotherBusWrapper.slnx `
  --configuration Release `
  --results-directory artifacts/coverage `
  --coverage `
  --coverage-output-format cobertura `
  --coverage-output coverage.xml
reportgenerator `
  "-reports:artifacts/coverage/coverage.xml" `
  "-targetdir:artifacts/coverage/html" `
  "-reporttypes:Html" `
  "-filefilters:-*.g.cs"
Invoke-Item artifacts/coverage/html/index.html
```

The report covers the `YetAnotherBusWrapper` and
`YetAnotherBusWrapper.Abstractions` assemblies. The `Build` job in GitHub
Actions shows the same summary on the page of the workflow run and uploads the
full report as the `coverage` artifact.

## Secret scanning

[Betterleaks](https://github.com/betterleaks/betterleaks) searches the
repository for committed secrets. [mise](https://mise.jdx.dev/) installs the
version set in `mise.toml`. Install mise, and then run these commands once from
the repository root:

```powershell
mise trust
mise install
```

Scan the history of all local branches, remote-tracking branches, and tags:

```powershell
mise run secrets:history
```

Scan only the current branch, including its earlier commits:

```powershell
mise run secrets:branch
```

Both commands scan commits, including their messages. They don't scan
uncommitted changes. They hide secret values in the output and fail when they
find a secret. The `CI` workflow runs `secrets:branch` on every pull request.

The rules are the Betterleaks defaults plus the ones in `.betterleaks.toml`. A
clean scan doesn't prove that there are no secrets, because Betterleaks reports
only values that match a rule.

If a secret was pushed, revoke it first. Deleting it in a new commit doesn't
remove it from the history. To ignore a false positive, add a
`betterleaks:allow` comment to its line before committing it.

## Workflow checks

[zizmor](https://github.com/zizmorcore/zizmor) checks the GitHub Actions
workflows and the Dependabot configuration for security problems, such as
actions that aren't pinned to a commit. mise installs it together with
Betterleaks, as described in [Secret scanning](#secret-scanning). Run it from
the repository root:

```powershell
mise run workflows:check
```

The command fails when it finds a problem. Some checks, such as the one for
actions with known vulnerabilities, need the GitHub API and run only when the
`GH_TOKEN` environment variable contains a GitHub token. The `CI` workflow runs
all of them on every pull request.

Actions are pinned to commit SHAs, with the version in a comment. Dependabot
opens pull requests that update both. To ignore a false positive, add a
`# zizmor: ignore[rule-name]` comment to its line, with the reason after it.

## Releasing

GitHub Actions builds and tests every pull request. The `CI` workflow can
also be started manually. To publish both packages to nuget.org, publish a
GitHub Release whose tag is the package version, such as `v1.2.3` or
`v1.2.3-beta.1`. The leading `v` is optional. The `Publish` workflow builds,
tests, and packs with that version, and then pushes the packages.
