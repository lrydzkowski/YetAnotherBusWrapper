# YetAnotherBusWrapper

YetAnotherBusWrapper connects ASP.NET Core applications to Azure Service Bus.
An application registers each queue, topic, and subscription once. It then
sends messages through a typed sender and receives them through a typed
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

The host registers the queue and its consumer, and binds their options from
its own configuration:

```json
{
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://example.servicebus.windows.net/;...",
    "Orders": {
      "QueueName": "orders",
      "CreateOnStartup": true,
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
string? connectionString = serviceBus["ConnectionString"];

builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddQueue<OrderPlaced>("orders")
        .Configure(options => options.ConnectionString = connectionString)
        .Bind(serviceBus.GetSection("Orders"));
    bus.AddQueueConsumer<OrderPlacedConsumer, OrderPlaced>()
        .Bind(serviceBus.GetSection("Orders:Consumer"));
});

WebApplication app = builder.Build();
app.Run();
```

Any class can now send an `OrderPlaced` message through
`IMessageSender<OrderPlaced>`, and `OrderPlacedConsumer` receives it.

## Registration

`AddYetAnotherBusWrapper` on the service collection is the single entry point.
Its callback receives a `YetAnotherBusWrapperBuilder`. Calling
`AddYetAnotherBusWrapper` more than once adds to the same registrations.

### Queues

`AddQueue<TMessage>(logicalEntityName)` registers a queue for a message type
under a logical entity name, and registers `IMessageSender<TMessage>` for
it. The logical entity name is the name the application uses in its own
options. The entity name in the namespace comes from `QueueName`.

`AddQueueConsumer<TConsumer, TMessage>()` registers a consumer for the queue
of `TMessage`. The queue must be registered first. A queue has at most one
consumer. When `TMessage` has several queues, pass `queueLogicalEntityName`
to choose one.

### Topics and subscriptions

`AddTopic<TMessage>(logicalEntityName)` registers a topic and its sender.

`AddTopicConsumer<TConsumer, TMessage>(subscriptionLogicalName)` registers
a consumer together with its own subscription on the topic of `TMessage`.
Register a consumer once per subscription to handle the same message type
independently in several consumers:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddTopic<PriceChanged>("prices")
        .Configure(options => options.ConnectionString = connectionString)
        .Bind(serviceBus.GetSection("Prices"));
    bus.AddTopicConsumer<PriceCacheConsumer, PriceChanged>("cache")
        .Bind(serviceBus.GetSection("Prices:Cache"));
    bus.AddTopicConsumer<PriceSearchIndexConsumer, PriceChanged>("search")
        .Bind(serviceBus.GetSection("Prices:Search"));
});
```

When `TMessage` has several topics, pass `topicLogicalEntityName` to choose
one.

A subscription has no connection string of its own. It uses the
connection of its topic.

### Several entities per message type

A message type can be registered for any number of queues and topics. Each
queue or topic carries one message type. A consumer registration names its
entity when the message type has several entities of that kind. One consumer
class can be registered for several entities:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddTopic<PriceChanged>("prices-eu")
        .Bind(serviceBus.GetSection("PricesEu"));
    bus.AddTopic<PriceChanged>("prices-us")
        .Bind(serviceBus.GetSection("PricesUs"));
    bus.AddTopicConsumer<PriceCacheConsumer, PriceChanged>(
            "cache",
            topicLogicalEntityName: "prices-eu"
        )
        .Bind(serviceBus.GetSection("PricesEu:Cache"));
    bus.AddTopicConsumer<PriceCacheConsumer, PriceChanged>(
            "cache",
            topicLogicalEntityName: "prices-us"
        )
        .Bind(serviceBus.GetSection("PricesUs:Cache"));
});
```

Each topic has its own options, so the topics can be in different namespaces.
To send to one of the entities, resolve its sender by key, as described in
[Keyed senders](#keyed-senders).

### Options

Each registration returns an `OptionsBuilder<T>` for its options type, so
the host decides where values come from. Use `Configure`, `Bind`,
`BindConfiguration`, `PostConfigure`, or any other options builder method.
Options are named options, and the name is the logical entity name. The
logical entity name of a subscription combines the topic's logical entity
name and the name passed to `AddTopicConsumer`, for example
`prices/cache`.

Shared values, such as the connection string, can come from one place and
entity values from another, as in the examples above. Options registered
later override earlier ones, so a `Bind` after `Configure` lets an entity
section override the shared connection string.

The library reads each entity's options once, when the host starts, and
keeps them until the app stops. Configuration reloads, such as an edited
`appsettings.json`, are not applied. Restart the app to apply new options.

To fill the options from environment variables, read them in your own code:

```csharp
bus.AddQueue<OrderPlaced>("orders")
    .Configure(options =>
    {
        options.ConnectionString = Environment.GetEnvironmentVariable(
            "ServiceBusConnection"
        );
        options.QueueName = Environment.GetEnvironmentVariable(
            "OrdersQueueName"
        );
    });
```

The callback passed to `AddYetAnotherBusWrapper` runs during registration, so it
has no service provider. To fill the options from registered services, use
`Configure<TDep>` or `PostConfigure<TDep>`. These run later and receive the
service:

```csharp
bus.AddQueue<OrderPlaced>("orders")
    .Configure<IOptions<ConnectionStringsOptions>>(
        (options, connectionStrings) =>
            options.ConnectionString = connectionStrings.Value.ServiceBus
    );
```

A scoped service cannot be used as `TDep` directly.

Queue, queue consumer, topic, and subscription options are validated when
the host starts. An enabled queue needs `QueueName`, an enabled topic needs
`TopicName`, and both need authentication settings as described in
[Authentication](#authentication). An enabled subscription needs
`SubscriptionName`. A missing value fails startup with a
message that names the logical entity name and the missing option. Disabled
entities skip validation, and so do the consumers of a disabled queue and
the subscriptions of a disabled topic.

Numeric and time options are validated at the same time, including options
that the current setup does not use. A value outside its range fails startup
with a message that names the logical entity name, the option, and the
allowed range:

- `MaxDeliveryCount`: at least `1`.
- `DuplicateDetectionWindow`: zero, or between 20 seconds and 7 days.
- `ClientRetry.MaxRetries`: between `0` and `100`.
- `ClientRetry.TryTimeout`: between zero and 1 hour.
- `ClientRetry.MaxDelay`: zero or more.
- `MaxConcurrentCalls` and `MaxConcurrentSessions`: at least `1`.
- `PrefetchCount`: zero or more.
- `MaxAutoLockRenewalDuration`: zero or more, or
  `Timeout.InfiniteTimeSpan`.
- `SessionIdleTimeout`: unset, or greater than zero.

`TransportType` is validated too. A value that `ServiceBusTransportType`
doesn't define fails startup.

When more than one registration fails validation, startup throws an
`AggregateException` that holds one `OptionsValidationException` for each
of them.

`QueueOptions`:

- `Enabled` (default `true`).
- `ConnectionString`: the connection string of the namespace. Set this or
  `FullyQualifiedNamespace`.
- `AdministrationConnectionString`: optional. When set, provisioning,
  deletion on shutdown, and existence health checks use it instead of
  `ConnectionString` or `Credential`. It can't be set together with `AdministrationCredential`.
- `FullyQualifiedNamespace`: the host name of the namespace, for example
  `example.servicebus.windows.net`. Set this or `ConnectionString`.
- `Credential`: the `TokenCredential` used with `FullyQualifiedNamespace`.
  It can't be bound from configuration. Set it in code.
- `AdministrationCredential`: optional. A `TokenCredential` that
  provisioning, deletion on shutdown, and existence health checks use with
  `FullyQualifiedNamespace` instead of `Credential`.
  It requires `FullyQualifiedNamespace`. It can't be bound from
  configuration. Set it in code.
- `QueueName`.
- `UseInstanceSuffix` (default `false`).
- `CreateOnStartup` (default `false`).
- `DeleteOnShutdown` (default `false`).
- `FailStartupOnProvisioningError` (default `false`).
- `MaxDeliveryCount` (default `10`). Applied when the library creates the
  queue.
- `DuplicateDetectionWindow` (default zero, which turns duplicate detection
  off). Applied when the library creates the queue.
- `BestEffort` (default `false`).
- `HealthCheck`: `Existence` (default) or `Peek`.
- `DisabledHealthStatus`: the `HealthStatus` that the health check reports while
  the queue is disabled, either `Healthy`, `Degraded` (default), or `Unhealthy`.
  It can be bound from configuration by name. See
  [Disabled entities](#disabled-entities).
- `MessageSerializer`: optional. The `IMessageSerializer` instance that the
  sender and consumers of this entity use instead of the application-wide one.
  It can't be bound from configuration. Set it in code, as described in
  [Serialization](#serialization).
- `TransportType`: the Azure SDK enum `ServiceBusTransportType`, either
  `AmqpTcp` (default) or `AmqpWebSockets`. Use `AmqpWebSockets` when outbound
  port 5671 is blocked. It connects over port 443. It can be bound from
  configuration by name. Entities that share a client need the same value, as
  described in [Clients and lifecycle](#clients-and-lifecycle).
- `ClientRetry`: `MaxRetries` (default `2`), `TryTimeout` (default 10
  seconds), and `MaxDelay` (default 2 seconds).

`TopicOptions` has the same options as `QueueOptions`, with `TopicName`
instead of `QueueName`, and without `MaxDeliveryCount` and `HealthCheck`.
A topic health check always checks existence. Subscriptions use the
`TransportType` and `MessageSerializer` of their topic.

`SubscriptionOptions`:

- `Enabled` (default `true`).
- `SubscriptionName`.
- `UseInstanceSuffix`, `CreateOnStartup`, `DeleteOnShutdown`, and
  `FailStartupOnProvisioningError` (all default `false`).
- `MaxDeliveryCount` (default `10`). Applied when the library creates the
  subscription.
- `HealthCheck`: `Existence` (default) or `Peek`.
- `DisabledHealthStatus`: the `HealthStatus` that the health check reports while
  the subscription is disabled, either `Healthy`, `Degraded` (default), or
  `Unhealthy`. It can be bound from configuration by name. A subscription
  disabled through its topic uses its own value. See
  [Disabled entities](#disabled-entities).
- The consumer processing options listed in
  [Processing options](#processing-options).

`QueueConsumerOptions`, returned by `AddQueueConsumer`, holds the consumer
processing options for a queue consumer.

### Registration rules

A message type can have several queues and topics, and each queue or topic
carries one message type. These registrations throw
`InvalidOperationException` immediately, inside the
`AddYetAnotherBusWrapper` callback:

- A second queue with the logical entity name of a registered queue, or a
  second topic with the logical entity name of a registered topic.
- A queue and a topic with the same message type and the same logical entity
  name, because the name is the key of the sender. With different message
  types they can share a name.
- A queue consumer for a message type without a queue, or a topic consumer for
  a message type without a topic.
- A queue consumer without `queueLogicalEntityName` for a message type with
  several queues, or a topic consumer without `topicLogicalEntityName` for a
  message type with several topics.
- A consumer that names a queue or topic that isn't registered or belongs to
  another message type.
- A second queue consumer for a queue that already has one.
- The same subscription name passed to `AddTopicConsumer` twice for one
  topic.

The rules also apply across several `AddYetAnotherBusWrapper` calls. A consumer
registration only sees the entities registered before it.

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
    bus.AddQueue<OrderPlaced>("orders")
        .Bind(serviceBus.GetSection("Orders"))
        .Configure(options =>
            options.MessageSerializer = new JsonMessageSerializer(
                integerEnumOptions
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

Each queue and topic connects to its namespace in one of two ways:

- With a connection string, set in `ConnectionString`.
- With Entra ID, by setting `FullyQualifiedNamespace` to the host name of
  the namespace and `Credential` to a `TokenCredential`, for example a
  managed identity.

Each entity chooses its own mode, so an application can move one entity at
a time from connection strings to a credential. A subscription uses the
settings of its topic.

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
    bus.AddQueue<OrderPlaced>("orders")
        .Configure<TokenCredential>((options, credential) =>
        {
            options.FullyQualifiedNamespace = "example.servicebus.windows.net";
            options.Credential = credential;
            options.QueueName = "orders";
        });
});
```

`FullyQualifiedNamespace` is a plain string, so it can also come from
`Bind`.

Startup fails with a message that names the logical entity name and the
option when an enabled queue or topic:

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

Disabled entities skip these rules.

Entities that use the same `FullyQualifiedNamespace` and the same
credential instance share one client. Two credential instances get two
clients, even if they represent the same identity, so register one
credential and reuse it. See [Clients and lifecycle](#clients-and-lifecycle).

The administration client, used for provisioning, deletion on shutdown,
and `Existence` health checks, connects with the first of these settings
that is set:

1. `AdministrationConnectionString`.
2. `FullyQualifiedNamespace` with `AdministrationCredential`.
3. The main settings of the entity: `ConnectionString`, or
   `FullyQualifiedNamespace` with `Credential`.

`AdministrationCredential` lets provisioning use a different identity from
the runtime one. The runtime identity in `Credential` then needs only Data
Sender and Data Receiver, and only the administration identity needs Data
Owner. The host creates both credentials, for example two
`ManagedIdentityCredential` instances for two user-assigned identities, and
reuses each instance for all entities. In this example
`runtimeCredential` and `administrationCredential` hold those instances:

```csharp
builder.Services.AddYetAnotherBusWrapper(bus =>
{
    bus.AddQueue<OrderPlaced>("orders")
        .Configure(options =>
        {
            options.FullyQualifiedNamespace = "example.servicebus.windows.net";
            options.Credential = runtimeCredential;
            options.AdministrationCredential = administrationCredential;
            options.QueueName = "orders";
            options.CreateOnStartup = true;
        });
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
            cancellationToken: cancellationToken
        );

        return result.MessageIds[0];
    }
}
```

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
        await _euSender.SendAsync(message, cancellationToken: cancellationToken);
        await _usSender.SendAsync(message, cancellationToken: cancellationToken);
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

`AddQueue` and `AddTopic` accept a `configureMessage` action that receives
the outgoing `ServiceBusMessage` and the message object. It runs after
serialization, on every message, so call sites don't have to set these
values:

```csharp
using YetAnotherBusWrapper.Sending;

bus.AddTopic<PriceChanged>(
    "prices",
    configureMessage: (serviceBusMessage, message) =>
    {
        serviceBusMessage.MessageId = MessageIdSanitizer.Sanitize(
            $"{message.ProductId}-{message.Price}"
        );
        serviceBusMessage.ApplicationProperties["productId"] =
            message.ProductId;
    }
);
```

When `configureMessage` leaves the message ID empty, the sender sets a new
GUID.

`MessageIdSanitizer.Sanitize` lowercases the value, keeps only letters and
digits, and cuts it to 128 characters. It returns a new GUID when nothing
is left. Use it to build message IDs from content for duplicate detection.

## Consuming

A consumer implements `IMessageConsumer<TMessage>.ConsumeAsync`. It
receives the deserialized message and a `MessageContext` with:

- `MessageId`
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

### Processing options

Queue consumer options and subscription options both have these processing
options:

- `MaxConcurrentCalls` (default `1`). Not used with sessions.
- `PrefetchCount` (default `0`).
- `MaxAutoLockRenewalDuration` (default 5 minutes). `TimeSpan.Zero` turns
  lock renewal off.
- `SessionsEnabled` (default `false`).
- `MaxConcurrentSessions` (default `8`). Used only with sessions.
- `SessionIdleTimeout` (default unset, which uses the Azure SDK default).
  Used only with sessions.

### Sessions

Set `SessionsEnabled` to handle the messages of one session in order. The
queue or subscription must require sessions, and every message needs a
session ID. Set the session ID in `configureMessage`. When the library
creates the queue or subscription, it sets `RequiresSession` from
`SessionsEnabled`, before it runs the create-options callback. An entity
that already exists is left unchanged, so it must already require sessions.

```csharp
bus.AddQueue<OrderPlaced>(
        "orders",
        configureMessage: (serviceBusMessage, message) =>
            serviceBusMessage.SessionId = message.OrderId
    )
    .Configure(options => options.ConnectionString = connectionString)
    .Bind(serviceBus.GetSection("Orders"));
bus.AddQueueConsumer<OrderPlacedConsumer, OrderPlaced>()
    .Configure(options =>
    {
        options.SessionsEnabled = true;
        options.MaxConcurrentSessions = 4;
        options.SessionIdleTimeout = TimeSpan.FromSeconds(30);
    });
```

### Correlation ID and logging

Every received message gets a correlation ID: the message's own
`CorrelationId` when it is set, and a new GUID otherwise. The library
opens a logging scope with the correlation ID, message ID, logical entity
name, and delivery count, so every log written while the message is
handled can be found together. Consumer exceptions are logged once, in
that scope. A consumer cancelled while the processor stops is logged at
`Information` instead of `Error`. Other errors reported by the Service Bus
processor, such as connection problems, are logged with the logical entity
name.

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

The library logs the exception and moves the message to the dead-letter
queue with that reason and description, even when the processor is
stopping. These rules apply:

- The reason and description are cut to 4,096 characters each.
- Only a directly thrown `DeadLetterException` counts. When it is the inner
  exception of another exception, the message is retried.
- The library doesn't copy other exception text to the message. Don't put
  sensitive data in the reason or description.
- If dead-lettering fails, for example because the message lock was lost, the
  library logs the error and Service Bus delivers the message again.

The built-in JSON serializer throws `DeadLetterException` with the reason
`DeserializationFailed` when a body is empty, null, or malformed, so these
messages are not retried. When a custom `IMessageSerializer` throws, the
message is retried, unless it throws `DeadLetterException`.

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

When the host starts, the library creates entities whose options set
`CreateOnStartup`. Queues and topics are created first, then subscriptions.
Consumers start after provisioning. An entity that already exists is left
unchanged and counts as success, so restarts are safe.

The library builds the create options from `MaxDeliveryCount` and
`DuplicateDetectionWindow`. A window greater than zero turns on duplicate
detection, so Service Bus drops repeated messages with the same message ID
within the window. For any other property, pass a callback that changes the
create options before the entity is created:

```csharp
bus.AddQueue<OrderPlaced>(
    "orders",
    configureCreateOptions: options =>
    {
        options.LockDuration = TimeSpan.FromMinutes(1);
        options.DefaultMessageTimeToLive = TimeSpan.FromDays(7);
    }
);
bus.AddTopic<PriceChanged>(
    "prices",
    configureCreateOptions: options => options.MaxSizeInMegabytes = 2048
);
bus.AddTopicConsumer<PriceCacheConsumer, PriceChanged>(
    "cache",
    configureCreateOptions: options =>
        options.DeadLetteringOnMessageExpiration = true
);
```

By default, a provisioning failure is logged and startup continues, so an
application with only send and listen rights still runs. Set
`FailStartupOnProvisioningError` on an entity to make its provisioning
failure stop startup.

When the host stops, all consumers stop in parallel first. Then the library
deletes the entities whose options set `DeleteOnShutdown`, subscriptions
first. Deletion also runs when a consumer fails to stop or the host shutdown
timeout elapses, and it does not observe the shutdown token. Deletion
failures are logged and never stop shutdown.

If startup fails after provisioning has begun, the library stops the
consumers it started and deletes the `DeleteOnShutdown` entities before it
rethrows the startup error. If this rollback fails, the library logs the
rollback failure and still rethrows the startup error.

## Entity names and the instance suffix

The entity name in the namespace is built from the configured name
(`QueueName`, `TopicName`, or `SubscriptionName`):

1. Every character except ASCII letters, digits, and hyphens is removed
   from the configured name and from the instance suffix, and leading and
   trailing hyphens are trimmed, and the rest is lowercased. A configured
   name or instance suffix with no letters or digits left fails with
   `InvalidOperationException`. When this step removes characters from the
   configured name, the library logs a warning with the configured and the
   changed name. Lowercasing alone logs nothing.
2. When `UseInstanceSuffix` is set, `-` and the instance suffix are added.
3. The name is cut to 260 characters for queues and topics and 50 for
   subscriptions. Only the configured part is cut, so the instance suffix
   stays whole. An instance suffix longer than 16 characters is replaced
   with the first 16 hex characters of its SHA-256 hash. Hyphens left at the
   end of the cut part are trimmed. Cutting logs a warning with the full and
   the cut name.

The instance suffix gives each running instance of an application its own
entity. By default it is the lowercased, trimmed `WEBSITE_INSTANCE_ID`
environment variable when App Service sets it, and the lowercased machine
name otherwise. Replace it with your own `IInstanceNameProvider`:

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

`UseInstanceNameProvider` also has an overload that takes an instance.

## Disabled entities

Set `Enabled` to `false` to deploy an application to an environment where
an entity doesn't exist. A disabled entity:

- is not provisioned or deleted,
- has no consumer running,
- skips options validation, so its connection string can be empty,
- reports `DisabledHealthStatus` from its health check, `Degraded` by default.

A subscription counts as disabled when its topic is disabled, so setting
`Enabled` to `false` on a topic also disables all of its subscriptions.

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
  the messages already sent. Cancellation still throws
  `OperationCanceledException`.

```csharp
SendResult result = await _sender.SendAsync(
    message,
    cancellationToken: cancellationToken
);
if (result.Status != SendStatus.Sent)
{
    _logger.LogInformation("Notification not sent: {Status}", result.Status);
}
```

## Clients and lifecycle

All registrations that use the same connection string share one
`ServiceBusClient`, so an application opens one connection per namespace.
Registrations that use a credential share a client when they use the same
`FullyQualifiedNamespace` and the same `Credential` instance. The same
applies to the administration client, which is shared per
`AdministrationConnectionString`, per `FullyQualifiedNamespace` and
`AdministrationCredential` instance, or per main connection when neither
administration option is set.

Both clients use the `ClientRetry` options of the registrations. The
administration client applies `MaxRetries`, `MaxDelay`, and `TryTimeout` to
each HTTP request it sends for provisioning and existence health checks. If
two enabled queues or topics share a client or an administration client
and have different `ClientRetry` options,
startup fails with a message that names both logical entity names. With
hosted services turned off, the same error is thrown when the first client
is created.

`TransportType` sets how the `ServiceBusClient` connects for sending,
receiving, and `Peek` health checks. Enabled queues and topics that share a
`ServiceBusClient` must have the same value. Otherwise startup fails with a
message that names both logical entity names, or, with hosted services
turned off, the error is thrown when the first client is created. The
administration client always uses HTTP, so entities that share only an
administration client can have different values. The Service Bus emulator
doesn't support `AmqpWebSockets`.

The library adds one hosted service. It provisions entities and starts
consumers when the host starts, and stops consumers and deletes entities
when the host stops. Starting and stopping more than once is safe.
Processors and clients are disposed when the host is disposed.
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

Add one health check per registered queue, topic, and subscription:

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

## Per-instance broadcast subscriptions

To invalidate an in-memory cache on every running instance, each instance
needs its own subscription on a shared topic. The library has no dedicated
API for this. Combine these options on the subscription:

- `UseInstanceSuffix` gives each instance its own subscription name.
- `AutoDeleteOnIdle`, set through the create-options callback, removes
  subscriptions of instances that stopped without a clean shutdown. Service
  Bus requires at least 5 minutes.
- `CreateOnStartup` creates the subscription when the instance starts.
- `DeleteOnShutdown` deletes it when the instance stops cleanly.

When several applications share the topic, put the application name in the
message, and let each consumer ignore messages meant for other
applications:

```csharp
public sealed record CacheInvalidated(string ApplicationName, string Key);
```

```csharp
bus.AddTopic<CacheInvalidated>("cache-invalidation")
    .Configure(options =>
    {
        options.ConnectionString = connectionString;
        options.TopicName = "cache-invalidation";
    });
bus.AddTopicConsumer<CacheInvalidatedConsumer, CacheInvalidated>(
        "local-cache",
        configureCreateOptions: options =>
            options.AutoDeleteOnIdle = TimeSpan.FromHours(1)
    )
    .Configure(options =>
    {
        options.SubscriptionName = "app-name";
        options.UseInstanceSuffix = true;
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    });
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

`WEBSITE_INSTANCE_ID` is 64 characters long, and subscription names are
cut to 50 characters. When the name doesn't fit, the instance ID is replaced
with a 16-character hash and `SubscriptionName` is cut to 33 characters, so
each instance still gets its own subscription. Keep `SubscriptionName` short,
or replace the instance name provider with a shorter value, to keep the
names readable.

## Keeping core code independent of Service Bus

Application core code can reference only `YetAnotherBusWrapper.Abstractions`.
It depends on `IMessageSender<TMessage>` and implements
`IMessageConsumer<TMessage>`, and it doesn't see Azure SDK types. The host
project references `YetAnotherBusWrapper` and registers the entities.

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
            cancellationToken: cancellationToken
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
features against a real Service Bus namespace, with one HTTP endpoint per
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

## Releasing

GitHub Actions builds and tests every pull request. The `CI` workflow can
also be started manually. To publish both packages to nuget.org, publish a
GitHub Release whose tag is the package version, such as `v1.2.3` or
`v1.2.3-beta.1`. The leading `v` is optional. The `Publish` workflow builds,
tests, and packs with that version, and then pushes the packages.
