# YetAnotherBusWrapper sample application

An ASP.NET Core application that uses main features of YetAnotherBusWrapper
against a real Azure Service Bus namespace. Each scenario has an HTTP
endpoint that sends a message, and a consumer that records what it
received.

## Project

`YetAnotherBusWrapper.Sample.Api` references `YetAnotherBusWrapper`. It
holds the messages, the consumers, `OrderService` with its `IOrderNotifier`
port, and the in-memory `ReceivedMessageLog` and `PriceCache`. It registers
all entities in `ServiceBus/ServiceBusServiceCollectionExtensions.cs`, maps
the endpoints, and implements `IOrderNotifier` with
`IMessageSender<OrderPlaced>`.

## Prerequisites

- A Service Bus namespace on the Standard or Premium tier. The Basic tier
  has no topics, and the sample also uses sessions and duplicate
  detection.
- A connection string with Manage rights. The application creates its
  queues, topics, and subscriptions on startup, deletes the per-instance
  subscription on shutdown, and runs existence health checks. All of these
  need Manage rights.
- A Microsoft Entra ID app registration for the `invoices` queue. You need its
  tenant ID, client ID, and a client secret.
- The host name of the namespace that has the `invoices` queue, for example
  `example.servicebus.windows.net`. It can be the namespace of the connection
  string or a different one, also on the Standard or Premium tier.
- Optionally, a second app registration in the same tenant, which handles
  administration of the `invoices` queue. You need its client ID and a client
  secret.
- [Role assignments](#role-assignments) on that namespace for the service
  principal of each app registration.
- Outbound access on these ports:
  - 5671 for sending and receiving with the connection string
  - 443 for the WebSockets connection, administration, and Entra ID sign-in

Without an app registration, [disable the invoices
queue](#disable-the-invoices-queue). The other scenarios need only the
connection string.

To run the other entities with a Send and Listen connection string, create them
yourself, set `CreateOnStartup`, `DeleteOnShutdown`, and
`FailStartupOnProvisioningError` to `false`, and set `HealthCheck` to
`Peek` on queues and subscriptions. Topic health checks always check
existence, so they report `Unhealthy` without Manage rights. Alternatively,
keep a Send and Listen connection string in `ServiceBus:ConnectionString`
and put a Manage connection string in
`ServiceBus:AdministrationConnectionString`, which provisioning and
existence checks use instead.

### Role assignments

The roles for the `invoices` queue depend on the number of identities. Each role
name starts with `Azure Service Bus`, for example `Azure Service Bus Data Owner`.

| Setup | Identity | Roles |
| --- | --- | --- |
| One identity | Runtime | Data Owner |
| Two identities | Runtime | Data Sender and Data Receiver |
| Two identities | Administration | Data Owner |

The runtime identity sends and receives. The administration identity creates the
queue, runs its existence health check, and deletes the queue on shutdown if
`DeleteOnShutdown` is set. With one identity, the runtime identity does all of
this.

## Run

Store the required values in user secrets and start the application:

```shell
cd samples/YetAnotherBusWrapper.Sample.Api
dotnet user-secrets set "ServiceBus:ConnectionString" "<connection string>"
dotnet user-secrets set "ServiceBusEntraId:FullyQualifiedNamespace" "<host>"
dotnet user-secrets set "ServiceBusEntraId:TenantId" "<tenant ID>"
dotnet user-secrets set "ServiceBusEntraId:ClientId" "<client ID>"
dotnet user-secrets set "ServiceBusEntraId:ClientSecret" "<client secret>"
dotnet run
```

The application listens on `http://localhost:5180`. Without a connection
string, startup fails with one validation error for each enabled queue and
topic that uses it, for example `Queue 'orders' requires ConnectionString.`
When a required `ServiceBusEntraId` value is missing, startup fails with an error
that names every missing required setting.

### Use a separate administration identity

This step is optional. To use a second app registration for administration of the
`invoices` queue, store both of its values:

```shell
dotnet user-secrets set "ServiceBusEntraId:AdministrationClientId" "<ID>"
dotnet user-secrets set "ServiceBusEntraId:AdministrationClientSecret" "<secret>"
```

When both are empty, the runtime identity handles administration. When only one
is set, startup fails with an error that names the missing setting.

### Disable the invoices queue

To run the sample without an app registration, disable the queue:

```shell
dotnet user-secrets set "ServiceBusEntraId:Invoices:Enabled" "false"
```

The application then needs no `ServiceBusEntraId` values and creates no
credential. `POST /invoices` returns 409, and `GET /health` reports `Degraded`
for the queue and for the overall status, which is the default for a disabled
entity.

### Try the scenarios

Send the requests in `YetAnotherBusWrapper.Sample.Api.http` from Visual
Studio, Rider, or the VS Code REST Client extension. Then check:

- the console log, where each consumer log line has the library's logging
  scope with the correlation ID, message ID, logical entity name, and
  delivery count,
- `GET /received`, which lists the messages that consumers handled, with
  their `MessageContext` values,
- `GET /health`, which lists one health check per queue, topic, and
  subscription.

## Configuration

All values come from the `ServiceBus`, `ServiceBusEntraId`, and `Sample`
sections of `appsettings.json`. The library doesn't read configuration itself.
Except for `invoices`, each registration binds the whole `ServiceBus` section
first, which provides the shared `ConnectionString`,
`AdministrationConnectionString`, and `ClientRetry`. It then binds its own
subsection, which can override them.

The `invoices` queue binds only `ServiceBusEntraId`. If it also bound
`ServiceBus`, it would have a connection string as well as a namespace, which
fails validation. `ServiceBusEntraId` settings:

- `FullyQualifiedNamespace`: the namespace host name, without `sb://`.
- `TransportType`: `AmqpWebSockets`.
- `TenantId`, `ClientId`, and `ClientSecret`: the values of the app
  registration. The sample creates the credential from them.
- `AdministrationClientId` and `AdministrationClientSecret`: optional values of
  a second app registration in the same tenant. The sample creates the
  administration credential from them and `TenantId`.
- `Invoices`: the options of the queue, such as `Enabled` and `QueueName`.

`Sample` settings:

- `InstanceName`: the instance suffix for entities that set
  `UseInstanceSuffix`. When empty, the machine name is used. Registered
  with `UseInstanceNameProvider`.
- `UseCustomMessageSerializer`: replaces the JSON serializer with
  `MessageTypeJsonSerializer`, which writes the same JSON and adds a
  `messageType` application property to every message. Like the built-in
  serializer, it throws `DeadLetterException` with the reason
  `DeserializationFailed` when a body is empty, null, or malformed, so the
  message isn't retried. Registered with `UseMessageSerializer`. The
  `stock-us` queue has its own serializer and ignores this setting.
- `DisableHostedServices`: calls `DisableHostedServices`. Nothing is
  provisioned and no consumer starts, but senders and health checks work.
  Use it for a send-only instance or for tools that only build the
  service container.

Any setting can also come from an environment variable, for example
`Sample__InstanceName=instance-2`.

## Scenarios

### Orders

`POST /orders` sends to the `orders` queue.

- `OrderService` sends through the `IOrderNotifier` port and doesn't know
  about Service Bus.
- `configureMessage` sets the correlation ID to the order ID.
- The queue is created with `MaxDeliveryCount` 5, and through
  `configureCreateOptions`, with a 1-minute lock duration and a 7-day time
  to live.
- `FailStartupOnProvisioningError` stops startup if the queue can't be
  created.
- The consumer runs with `MaxConcurrentCalls` 4, `PrefetchCount` 8, and a
  10-minute `MaxAutoLockRenewalDuration`.

### Retries and the dead-letter queue

`POST /payments` sends to the `payments` queue, which has
`MaxDeliveryCount` 3. An ordinary exception from the consumer causes a retry.
A `DeadLetterException` moves the message to the dead-letter queue at once.
The library logs each failure.

For a valid amount, the consumer throws `InvalidOperationException` until
`DeliveryCount` is greater than `failuresToSimulate`:

- With `failuresToSimulate` 1, the message succeeds on the second
  delivery.
- With `failuresToSimulate` 5, every delivery fails. After the third,
  Service Bus moves the message to the dead-letter queue with the reason
  `MaxDeliveryCountExceeded`.

A retry can't fix an `amount` of zero or less. The endpoint accepts it on
purpose, and the consumer throws `DeadLetterException` on the first delivery,
before any simulated failure. The message gets the reason `InvalidAmount` and
a description.

To see the reason and description, open the `sample-payments` queue in
the Azure portal, select Service Bus Explorer, and peek the messages in the
dead-letter subqueue. The values are in the `DeadLetterReason` and
`DeadLetterErrorDescription` properties of each message.

### Sessions

`POST /shipments/{id}/statuses` sends a list of statuses to the
`shipments` queue.

- `configureMessage` sets the session ID to the shipment ID.
- The consumer sets `SessionsEnabled`, `MaxConcurrentSessions`, and
  `SessionIdleTimeout`, so the statuses of one shipment are handled in
  order. Because `SessionsEnabled` is set, the library creates the queue
  with `RequiresSession`.
- The queue's health check uses `Peek`.

### Collections, oversized messages, and scheduled enqueue

`POST /reports` sends `count` messages to the `reports` queue in one call.
The sender splits them into as many batches as needed. A positive
`delaySeconds` sets `SendOptions.ScheduledEnqueueTime`, and the consumer
receives the messages when they are due.

Two optional fields show what happens when a message is too large for a batch:

- `oversizedPositions` lists the zero-based positions of the reports to make
  oversized. The server generates more than 1 MB of content for each, which
  exceeds the batch limit on the Standard and Premium tiers. The endpoint
  returns 400 for positions outside `count`, duplicates, and more than five
  positions.
- `skipOversizedMessages` sets `SendOptions.SkipOversizedMessages`. The default
  is `false`.

The result depends on both fields:

- Without oversized reports, the status is `Sent`.
- With skipping on, the status is `PartiallySent` when some reports are
  oversized and `Skipped` when all are. `OversizedMessageIndexes` lists the
  skipped positions, which match `oversizedPositions`.
- With skipping off, the sender throws `InvalidOperationException` for the first
  oversized report, and the endpoint returns 409 with the exception message.
  Reports before the oversized one may already be sent. Those after it aren't.

Skipping also works with `delaySeconds`. The remaining reports are scheduled.

### Disabled entities

`POST /audit` sends to the `audit` queue, which has `Enabled` set to
`false`. No consumer runs and nothing is provisioned. Sending throws
`InvalidOperationException`, which the endpoint returns as 409.

The queue is disabled on purpose, so `DisabledHealthStatus` is set to
`Healthy`. The health check reports that status, and the queue doesn't degrade
the overall status. Remove the setting from `appsettings.json` to get the
default `Degraded` back.

The `SAMPLE_AUDIT_QUEUE_NAME` environment variable overrides the queue
name. Host code reads it in `PostConfigure`, which shows how to fill
options from environment variables.

### Several entities per message type, keyed senders, and a serializer per entity

`POST /stock/eu` and `POST /stock/us` send a `StockChanged` message to the
`stock-eu` or `stock-us` queue. Any other region returns 404. Region names are
case-sensitive.

- `StockChanged` is registered with `AddQueue` once for each queue, under
  different logical entity names.
- Each queue's sender is a keyed service whose key is the logical entity name.
  The endpoint gets both with `[FromKeyedServices]` and picks one by region.
  Resolving `IMessageSender<StockChanged>` without a key throws, because the
  message type has two queues. `PriceChanged` has one topic, so the prices
  endpoint uses its sender without a key.
- `StockChangedConsumer` handles both queues. It is registered with
  `AddQueueConsumer` once for each logical entity name.
- `MessageContext` doesn't contain the logical entity name, so the message
  carries its region. `GET /received` shows it.

The senders write the `reason` enum in different formats. For the same request,
the message bodies are:

```json
{"region":"eu","productId":"product-1","quantityChange":-2,"reason":"Sold"}
```

```json
{"region":"us","productId":"product-1","quantityChange":-2,"reason":1}
```

- `stock-eu` uses the application-wide serializer, which writes enums as
  strings.
- `stock-us` sets `MessageSerializer` in its options to a `JsonMessageSerializer`
  without the string enum converter. Its sender and its consumer both use it.

The serializer of `stock-us` ignores `UseCustomMessageSerializer` and the
application-wide JSON options set with `ConfigureJsonSerializerOptions`. With
`UseCustomMessageSerializer` set to `true`, `stock-eu` messages get the
`messageType` application property and `stock-us` messages don't.

To compare the bodies, disable the consumers so that the messages stay in the
queues. Start the application once to create the queues, restart it with
`Sample__DisableHostedServices=true`, and send both requests. Then peek the
`sample-stock-eu` and `sample-stock-us` queues in Service Bus Explorer. After a
restart without the setting, `StockChangedConsumer` reads both messages.
`GET /received` shows `reason` as a string for both, because it returns the
deserialized messages.

### Entra ID authentication and WebSockets

`POST /invoices` sends an `InvoiceIssued` message to the `invoices` queue, and
`InvoiceIssuedConsumer` records it. The queue connects with a
`ClientSecretCredential` over `AmqpWebSockets`. All other entities use the
connection string over `AmqpTcp`.

- The host registers one `ClientSecretCredential` as a `TokenCredential`
  singleton. The registration of the queue sets it on `QueueOptions.Credential`
  in code, because a credential can't be bound from configuration. To add
  another entity to this connection, set the same instance on it.
- When both administration values are set, the host creates a second
  `ClientSecretCredential`, registered as a keyed singleton. The registration of
  the queue sets it on `QueueOptions.AdministrationCredential`. Otherwise, that
  option stays unset and the library uses `Credential` for administration.
- The credentials are created only when the queue is enabled, because the
  constructor rejects missing values.
- `AmqpWebSockets` uses port 443, so this connection works where port 5671 is
  blocked.
- Both connections can use the same namespace or different ones.

### Topics, message IDs, and duplicate detection

`POST /prices` sends to the `prices` topic. `GET /prices/{productId}`
reads the price that the `cache` consumer stored.

- The `cache` and `search` subscriptions each have a consumer, and both
  receive every message.
- `configureMessage` builds the message ID from the content with
  `MessageIdSanitizer` and adds a `productId` application property.
- The topic has a 10-minute `DuplicateDetectionWindow`, so the same price
  sent twice is delivered once.
- The `cache` subscription is created with
  `DeadLetteringOnMessageExpiration`.

### Per-instance broadcast subscriptions

`POST /cache-invalidations` sends to the `cache-invalidation` topic, and
every running instance removes the price from its own cache.

- `UseInstanceSuffix` gives each instance its own `local-cache`
  subscription.
- `AutoDeleteOnIdle` (1 hour) removes subscriptions of instances that
  stopped without a clean shutdown.
- `CreateOnStartup` and `DeleteOnShutdown` create and delete the
  subscription with the instance.
- The consumer ignores messages whose `applicationName` belongs to another
  application.

To see two instances receive the message, start a second one on another
port with another instance name:

```shell
dotnet run -- --urls http://localhost:5181 --Sample:InstanceName=instance-2
```

### Best-effort senders

`POST /notifications` sends to the `notifications` topic, which has
`BestEffort` set to `true`. The endpoint returns `Sent`. Set
`ServiceBus:Notifications:Enabled` to `false`, and the same request
returns `Skipped` instead of throwing. A send failure returns `Failed`.

### Health checks

`GET /health` returns the result of
`AddHealthChecks().AddYetAnotherBusWrapper()`, with one check per entity
named `yetanotherbuswrapper-<kind>-<logical entity name>`.

### Client sharing

The sample has two `ServiceBusClient` instances:

- One for the `invoices` queue, which uses the credential and
  `AmqpWebSockets`.
- One for all other queues and topics. They use the same connection string,
  `ClientRetry` options, and `TransportType`.

Entities share a client when they use the same connection string, or the same
namespace and credential instance. The two connections authenticate differently,
so they have separate clients even in the same namespace.

A client has one transport type, so all entities that share it must use the
same `TransportType`. Setting `AmqpWebSockets` on only one of the connection
string entities fails startup. An entity that needs WebSockets while the others
use `AmqpTcp` needs its own connection, as `invoices` has.

## Errors that stop the application

With its required settings set, the sample doesn't break any of these rules. To
see an error, change `ServiceBusServiceCollectionExtensions.cs` or
`appsettings.json`.

These registrations throw inside the `AddYetAnotherBusWrapper` callback:

- A second `AddQueue` with the logical entity name of a registered queue, or a
  second `AddTopic` with the logical entity name of a registered topic. A
  message type can have several queues and topics if their logical entity names
  differ.
- A queue and a topic with the same message type and the same logical entity
  name.
- `AddQueueConsumer` for a message type without a queue, or `AddTopicConsumer`
  for a message type without a topic. Register the queue or topic before its
  consumer.
- `AddQueueConsumer` without `queueLogicalEntityName` for a message type with
  several queues, or `AddTopicConsumer` without `topicLogicalEntityName` for a
  message type with several topics.
- A consumer that names a queue or topic that isn't registered or belongs to
  another message type.
- A second `AddQueueConsumer` for the same queue.
- The same logical subscription name passed to `AddTopicConsumer` twice for one
  topic.

Startup fails when an enabled queue or topic has invalid authentication
settings:

- Neither `ConnectionString` nor `FullyQualifiedNamespace` is set, or both are.
- `FullyQualifiedNamespace` is set without `Credential`.
- `Credential` is set together with `ConnectionString`.
- `FullyQualifiedNamespace` contains `://` or `;`, so it isn't a host name.
- `AdministrationCredential` is set without `FullyQualifiedNamespace`, or
  together with `AdministrationConnectionString`.

The sample adds its own check. While the `invoices` queue is enabled, startup
fails when `FullyQualifiedNamespace`, `TenantId`, `ClientId`, or `ClientSecret`
is missing from `ServiceBusEntraId`, or when only one of `AdministrationClientId`
and `AdministrationClientSecret` is set.

Startup also fails when an enabled entity has no entity name or has a numeric,
time, or `TransportType` value that isn't allowed. The
[library README](../README.md#options) lists the allowed values.

Enabled queues and topics that share a client must have matching settings:

- Those that share a `ServiceBusClient` need the same `ClientRetry` options and
  the same `TransportType`. They share it when they use the same connection
  string, or the same `FullyQualifiedNamespace` and `Credential` instance.
- Those that share an administration client need the same `ClientRetry` options.
  They share it when they use the same administration connection string, or the
  same `FullyQualifiedNamespace` and `AdministrationCredential` instance.
  Without administration settings, the main connection is used instead.

A mismatch fails startup. With `DisableHostedServices`, the error is thrown
when the first client is created.
