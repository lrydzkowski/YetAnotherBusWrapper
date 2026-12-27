# Spec: Show the new library features in the sample application

Status: ready-for-agent

## Problem Statement

The sample application shows how to use YetAnotherBusWrapper against a real
namespace. The `develop` branch adds seven features to the library, and the
sample uses none of them:

- Entra ID authentication with `FullyQualifiedNamespace`, `Credential`, and
  `AdministrationCredential`
- dead-lettering with `DeadLetterException`
- several entities per message type, with keyed senders
- a serializer per entity with `MessageSerializer`
- skipping oversized messages with `SkipOversizedMessages`
- `DisabledHealthStatus`
- `TransportType`

An application developer who evaluates these features has only README snippets
and can't run them. The sample README also describes a registration rule that
no longer exists, and it doesn't list what the new features need in Azure.

## Solution

The sample shows all seven features, each through an HTTP endpoint, the health
endpoint, or configuration:

- A new `Invoices` feature uses a second connection, which authenticates with
  `ClientSecretCredential` and uses `AmqpWebSockets`. An optional second
  identity handles administration.
- A new `Stock` feature sends one message type to two queues through keyed
  senders. One of the queues has its own serializer.
- The existing payments scenario also shows dead-lettering.
- The existing reports scenario also shows oversized messages.
- The disabled audit queue reports `Healthy`.

All other scenarios keep working as they do now. The sample README lists
everything needed to run the application, including the Entra ID app
registration and its roles.

## User Stories

1. As an application developer, I want the sample README to list every
   prerequisite, so that I can prepare Azure before I start the application.
2. As an application developer, I want the README to say which Service Bus
   tiers work, so that I don't create a Basic namespace.
3. As an application developer, I want the README to list the connection
   string, namespace host name, tenant ID, client ID, and client secret, so
   that I know which values to collect.
4. As an application developer, I want a `dotnet user-secrets set` command for
   each required value, so that I can configure the sample by copying commands.
5. As an application developer, I want the secrets to be empty in the committed
   settings, so that no secret ends up in the repository.
6. As a platform engineer, I want the README to list the role assignments that
   each identity needs, so that I can grant the smallest set of rights.
7. As a platform engineer, I want the README to list the outbound ports, so
   that I can open the firewall before the first run.
8. As an application developer, I want startup to fail with a message that
   names each missing Entra ID setting, so that I can fix the configuration
   without reading the code.
9. As an application developer without an app registration, I want to disable
   the invoices queue with one setting, so that I can run the other scenarios
   with only a connection string.
10. As an application developer, I want both connections to work with the same
    namespace, so that one namespace is enough to run the sample.
11. As an application developer, I want the connections to accept different
    namespaces, so that I can see one application use two of them.
12. As an application developer, I want to see an entity connect with a
    `ClientSecretCredential`, so that I can copy the setup.
13. As an application developer, I want to see entities with a connection
    string and an entity with a credential in one application, so that I know I
    can move entities one at a time.
14. As an application developer, I want the credential to come from dependency
    injection, so that I can see how to reuse one instance.
15. As an application developer, I want to send an invoice through an HTTP
    endpoint and see it consumed, so that I can confirm that the credential
    connection works.
16. As an application developer, I want the credential connection to use
    `AmqpWebSockets`, so that I can see how to connect when port 5671 is
    blocked.
17. As an application developer, I want the README to explain why the WebSockets
    entity needs its own connection, so that I don't mix transport types on a
    shared client.
18. As a platform engineer, I want to set a separate identity for
    administration, so that the runtime identity needs only Data Sender and
    Data Receiver.
19. As an application developer, I want the runtime identity to handle
    administration when no separate identity is set, so that one app
    registration is enough.
20. As an application developer, I want startup to fail when only one of the
    two administration values is set, so that a typing mistake doesn't switch
    the identity silently.
21. As an application developer, I want to see one message type registered for
    two queues, so that I don't declare duplicate types.
22. As an application developer, I want to choose the queue by region in the
    request, so that I can see a keyed sender being selected.
23. As an application developer, I want one consumer class to handle both
    queues, so that I can see how to register a consumer for a named queue.
24. As an application developer, I want the received message to show its region,
    so that I can tell which queue it came through.
25. As an application developer, I want an unknown region to return a clear
    error, so that I don't get an unhandled exception.
26. As an application developer, I want one stock queue to write enums as
    integers and the other as strings, so that I can compare the two message
    bodies.
27. As an application developer, I want both formats to be read correctly by
    the same consumer class, so that I can see that a queue's serializer is
    used for sending and consuming.
28. As an application developer, I want the README to say that a queue's own
    serializer ignores the application-wide serializer settings, so that the
    `UseCustomMessageSerializer` switch doesn't confuse me.
29. As an application developer, I want a payment with an invalid amount to go
    to the dead-letter queue on its first delivery, so that I can compare
    dead-lettering with retries.
30. As an application developer, I want the dead-lettered payment to have a
    reason and a description, so that I can find them in Service Bus Explorer.
31. As an application developer, I want the sample's custom serializer to
    dead-letter unreadable bodies, so that I can copy a serializer that behaves
    like the built-in one.
32. As an application developer, I want to choose which reports are oversized,
    so that I can compare the request with the returned positions.
33. As an application developer, I want the server to generate the large
    content, so that my HTTP request stays small.
34. As an application developer, I want to turn skipping on, so that I can see
    `PartiallySent` and the skipped positions.
35. As an application developer, I want to make every report oversized, so that
    I can see `Skipped`.
36. As an application developer, I want to leave skipping off, so that I can see
    the default failure as a problem response.
37. As an application developer, I want existing report requests to behave as
    before, so that the batching and scheduling examples stay valid.
38. As an application developer, I want the disabled audit queue to report
    `Healthy`, so that a queue disabled on purpose doesn't degrade the overall
    status.
39. As an application developer, I want the README to say how to get the
    default `Degraded` back, so that I understand what the option changes.
40. As an application developer, I want a ready-made HTTP request for each new
    case, so that I can try it from my editor.
41. As an application developer, I want the README's list of startup and
    registration errors to match the current rules, so that I can rely on it.

## Implementation Decisions

### Invoices and the Entra ID connection

- A new `Invoices` feature has a message type `InvoiceIssued`, a consumer that
  records what it received, and a `POST /invoices` endpoint. It follows the
  structure of the existing sample features.
- The `invoices` queue has its own top-level configuration section,
  `ServiceBusEntraId`. Its registration doesn't bind the shared `ServiceBus`
  section, because that would give the queue a connection string as well as a
  namespace, which fails validation.
- The section contains `FullyQualifiedNamespace`, `TransportType`, `TenantId`,
  `ClientId`, `ClientSecret`, `AdministrationClientId`,
  `AdministrationClientSecret`, and an `Invoices` subsection with the queue
  options. The committed values for the namespace, IDs, and secrets are empty.
- The connection uses `AmqpWebSockets`. Existing entities use the default
  `AmqpTcp`. The application therefore has two clients.
- The queue is enabled by default, is created on startup, and has the entity
  name `sample-invoices`. A default run therefore needs both connections.
- The runtime credential is a `ClientSecretCredential`. The host creates one
  instance and shares it through dependency injection. The library options
  receive it in code, because credentials can't be bound from configuration.
- The administration credential is a second `ClientSecretCredential` in the
  same tenant. It is used only when both administration values are set. When
  both are empty, the runtime credential handles administration.
- The sample validates its own Entra ID settings at startup. Missing tenant ID,
  client ID, or client secret fails startup, and so does setting only one
  administration value. Each message names the setting and never contains a
  secret value.
- The Entra ID checks apply only while the invoices queue is enabled. When it
  is disabled, credentials must not be created, because the constructor of
  `ClientSecretCredential` rejects missing values.
- While the queue is disabled, `POST /invoices` returns 409, as the audit
  endpoint does.
- The sample project gets a reference to `Azure.Identity`, with its version in
  central package management. Version 1.21.0 is in the local NuGet cache and
  supports `net10.0`. The library projects don't reference it, as ADR 0003
  requires.

### Stock

- A new `Stock` feature has a message type `StockChanged`, one consumer class,
  and a `POST /stock/{region}` endpoint. The regions are `eu` and `us`.
- The message type is registered for two queues with the logical entity names
  `stock-eu` and `stock-us`. The consumer class is registered once for each
  queue by its logical entity name.
- Both queues use the existing `ServiceBus` connection and are created on
  startup.
- The endpoint picks the keyed sender for the region. An unknown region returns
  404.
- The message carries its region, because `MessageContext` doesn't expose the
  logical entity name.
- The message has an enum for the reason of the change. `stock-us` has its own
  JSON serializer that writes enums as integers. `stock-eu` uses the
  application-wide serializer, which writes strings.
- The prices scenario doesn't change. Its unkeyed sender stays valid because
  its message type still has one topic.

### Payments and the custom serializer

- The payments consumer throws `DeadLetterException` with the reason
  `InvalidAmount` and a description when the amount is zero or negative. This
  check runs before the simulated failures.
- The endpoint accepts such amounts on purpose, so that the consumer rejects
  them.
- The sample's custom serializer throws `DeadLetterException` with the reason
  `DeserializationFailed` when a body is empty, null, or malformed.

### Reports

- The reports request gets two optional fields: a list of zero-based positions
  to make oversized, and a flag that turns on skipping. Requests without them
  behave as before.
- Positions are zero-based so that they match `OversizedMessageIndexes`.
  Validation rejects positions outside the requested count, duplicates, and
  more than five positions. The last rule limits memory use.
- The server generates the content of an oversized report. Its body is larger
  than 1 MB, which exceeds the batch limit of both the Standard tier (256 KB)
  and the Premium tier (1 MB). Normal reports have no such content.
- With skipping on, the endpoint returns the send result: `PartiallySent` when
  some reports were skipped and `Skipped` when all were.
- With skipping off, the sender throws `InvalidOperationException` and the
  endpoint returns 409 with the exception message. It uses 409 because the
  sender throws the same exception type for a disabled queue.
- Skipping also works together with the existing scheduled enqueue delay.

### Audit

- The disabled audit queue sets `DisabledHealthStatus` to `Healthy` in
  configuration.

### Documentation

- The sample README lists these prerequisites:
  - an existing namespace on the Standard or Premium tier
  - a connection string with Manage rights
  - an Entra ID app registration with its tenant ID, client ID, and client
    secret
  - the namespace host name, for example `example.servicebus.windows.net`
  - the role assignments: Data Owner for a single identity, or Data Sender and
    Data Receiver for the runtime identity and Data Owner for the
    administration identity
  - outbound access on port 5671 for the connection string entities, and on
    port 443 for WebSockets, administration, and Entra ID sign-in
- It has a user secrets command for each required value and for the optional
  administration values. It also explains how to disable the invoices queue.
- It describes the new and changed scenarios and the new settings. The client
  sharing section describes two clients.
- The list of errors that stop the application is corrected. A second queue or
  topic for a message type is now allowed. The list instead covers duplicate
  logical entity names, a consumer without an entity name for a message type
  with several entities, and invalid authentication settings.
- The HTTP request file gets requests for an invoice, both stock regions, an
  invalid payment amount, partially sent reports, fully skipped reports, and
  the failure without skipping.

## Testing Decisions

- A good check looks at external behavior: whether the application starts, the
  startup error, and the HTTP response. It doesn't inspect registrations or
  private types.
- There is one seam: the running sample application, called over HTTP. The
  sample has no automated tests today, and this work doesn't add a test
  project for it.
- The solution must build, and the existing tests must pass unchanged. The
  integration tests need the Service Bus emulator in Docker. If it isn't
  available, report that they didn't run.
- Start the sample with hosted services disabled, a placeholder connection
  string, and placeholder Entra ID values. Then check behavior that needs no
  network:
  - the application starts with the invoices queue enabled
  - startup fails and names the setting when a required Entra ID value is
    missing, or when only one administration value is set
  - the application starts without Entra ID values when the invoices queue is
    disabled, and `POST /invoices` then returns 409
  - `POST /audit` returns 409
  - `POST /stock/{region}` returns 404 for an unknown region
  - `POST /reports` returns 400 for invalid oversized positions
  - `GET /received` returns an empty list
- The library behavior behind each feature is already covered by the existing
  integration tests. The sample doesn't repeat them.
- Sending, consuming, dead-lettering, provisioning, health results, and Entra
  ID sign-in need a real namespace. A person checks them with the HTTP request
  file. Each ticket must report these checks as not run.
- Lint changed Markdown files with markdownlint.

## Out of Scope

- Changes to the library, its public API, or its tests.
- A test project for the sample application.
- Running the sample against the Service Bus emulator. The emulator supports
  neither Entra ID tokens nor `AmqpWebSockets`.
- Other credential types, such as `DefaultAzureCredential` or
  `ManagedIdentityCredential`.
- Moving existing scenarios to the Entra ID connection.
- Creating the namespace, the app registration, or the role assignments with
  scripts.
- An endpoint that reads the dead-letter queue.

## Further Notes

- The managed identity spec listed sample changes as out of scope because the
  sample "runs against the emulator". The sample README says that it runs
  against a real namespace, so that reason doesn't apply here.
- No ADR or glossary change is needed. The work follows ADR 0003 (options don't
  depend on configuration), ADR 0004 (dead-lettering by exception), and
  ADR 0005 (several entities per message type).
- The batch limits come from the
  [Service Bus quotas](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-quotas)
  page.
- Some details were chosen while writing this spec and weren't discussed: 404
  for an unknown region, 409 for an oversized report without skipping, and the
  limit of five oversized positions.
