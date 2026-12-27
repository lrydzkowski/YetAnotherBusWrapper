# Spec: Close integration test coverage gaps

Status: ready-for-agent

## Problem Statement

A review of the public API and options in `src/` against the integration test
cases in `tests/YetAnotherBusWrapper.Tests.Integration/Features` found
behavior that no integration test runs. Some of it is tested only on queues,
only on the send side, or only through option validation. A regression in
these paths would not fail the build.

## Scope

In scope (numbers match the original gap analysis):

1. Custom serialization when consuming (`ConfigureJsonSerializerOptions`,
   `UseMessageSerializer`).
2. Not in scope, see "Out of scope".
3. The default instance name provider (`EnvironmentInstanceNameProvider`) and
   the generic `UseInstanceNameProvider<TProvider>()` overload.
4. Not in scope, see "Out of scope".
5. Cancelling `SendAsync`, especially with `BestEffort` enabled.
6. Topic versions of queue-only scenarios: best-effort failure, duplicate
   detection, topic creation failure, lock renewal on subscriptions.
7. Session consumer failures: retries, dead-lettering, ordering.
8. Health check edge cases: missing bus registration, instance suffix.
9. Calling `AddYetAnotherBusWrapper` more than once.

## Out of scope

- Gap 2, sending, consuming and provisioning with a `TokenCredential`. The
  Service Bus emulator doesn't support Microsoft Entra ID; it accepts only its
  static connection string (Microsoft Learn, "Overview of the Azure Service
  Bus emulator", and the `Azure/azure-service-bus-emulator-installer`
  README).
- Gap 4, observable `PrefetchCount` behavior. It is hard to observe from
  outside the processor.
- Observable `SessionIdleTimeout` behavior.

## Emulator facts that affect the tests

- Image `mcr.microsoft.com/azure-messaging/servicebus-emulator:2.0.1`, set in
  `Common/Emulator/ServiceBusEmulatorFixture.cs`.
- Authentication: connection string only.
- Administration operations: supported with `ServiceBusAdministrationClient`
  on port 5300 (the fixture already uses the HTTP connection string).
- Quotas: 256 KB message size, 50 queues or topics per namespace, 50
  subscriptions per topic, 10 concurrent connections, 1 hour message TTL.
- The docs say nothing about sessions, scheduled messages, duplicate
  detection, dead-lettering or lock renewal. Existing tests use all of them
  against 2.0.1, so they work in practice. Session abandon and redelivery
  order, and duplicate detection on topics, are not yet proven. If one of
  them doesn't work, report it; don't weaken the expectation.

## Test conventions to follow

- One feature folder per area under `Features/<Feature>/` with
  `<Feature>Tests.cs`, `Data/I<Feature>TestCase.cs` and
  `Data/TestCases/T##<Name>.cs` registered in `TestCasesGenerator`.
- Each `T##` class has a description comment and an `// Expect:` comment
  directly above the class declaration.
- One `[Theory]` per test class, fed by `TestCasesGenerator`, verified with
  `Verify(result, _verifySettings).UseParameters(testCaseId.ToString("D3"))`.
- Use `TestCaseScope` for entity names, logs and the emulator inspector, and
  `TestHostBuilder.Build` for the host.
- Pick an existing `EmulatorTestCollection1` to `4` for new test classes.
- Add new interface members as default interface members so existing test
  cases compile unchanged.
- Existing `.verified.txt` snapshots must not change. If one does, stop and
  investigate instead of accepting it.
- Review each new `.received.txt` before accepting it as `.verified.txt`.
- C# files use CRLF line endings (`.editorconfig`).

## Planned test cases

### Gap 5: cancelling `SendAsync` (BestEffortSending)

Runner change: add `bool CancelSend => false` to
`IBestEffortSendingTestCase`. When it is true, pass an already-cancelled
token to the queue `SendAsync` call.

- `T06CancelledSendToBestEffortQueue`: send to an enabled best-effort queue
  with a cancelled token. Expect `OperationCanceledException` (or a subclass)
  instead of a `Failed` result, no "Failed to send" error log, and an empty
  queue.

Code under test: the `when (entityState.BestEffort && exception is not
OperationCanceledException)` filter in `Sending/MessageSender.cs`.

### Gap 6: topic versions of queue-only scenarios

BestEffortSending (no runner change; the runner never creates the topic):

- `T07MissingTopic`: send one order to an enabled best-effort topic that
  doesn't exist. Expect `Failed` with no message IDs and an Error log saying
  0 of 1 messages were sent to topic 'orders'.

TopicProvisioning (`ConfigureTopicCreateOptions` already exists):

- `T11TopicProvisioningFailureFailsStartup`: the topic create options
  callback throws and `FailStartupOnProvisioningError` is on. Expect
  `StartAsync` to throw `InvalidOperationException`, a "Failed to create
  topic" error log, and no topic or subscriptions.
- `T12TopicProvisioningFailureContinuesStartup`: the same with
  `FailStartupOnProvisioningError` off. Expect the host to start and stop
  without throwing, a topic error log, and whatever the subscription
  provisioning does without a topic, recorded in the snapshot.

ConsumerProcessing (the interface already has `EntityKind` and
`LockDuration`):

- `T06SubscriptionLockRenewedByDefault`: subscription version of T04. A 5
  second lock duration and an 8 second hold. Expect one delivery, completion
  succeeds, no processor errors.
- `T07SubscriptionLockRenewalDisabled`: subscription version of T05 with
  `MaxAutoLockRenewalDuration` zero. Expect two deliveries and processor
  errors with source Complete.

DuplicateDetection (runner change): add
`ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue`. For
`Subscription`, create the topic with `DuplicateDetectionWindow` and one
subscription on startup, send through the topic sender, and peek the
subscription. Add nullable topic and subscription fields to the result
record; existing snapshots must stay unchanged.

- `T05TopicSameMessageIdInSeparateSends`: two orders with the same ID in two
  sends to a topic with a 1 minute window. Expect both sends `Sent` and only
  the first order in the subscription.
- `T06TopicDuplicateDetectionOff`: the same with a zero window. Expect both
  orders in the subscription.

Optional, recommended to skip: Batching `T06` (topic collection larger than
the batch limit) and ScheduledEnqueue `T03` (scheduled message on a topic).
`MessageSender` is shared by queues and topics, so these repeat the same
code.

### Gap 7: session consumer failures (RetriesAndDeadLettering)

Runner change: add `bool SessionsEnabled => false`. When it is true, set
`QueueConsumerOptions.SessionsEnabled = true` (the provisioner then creates
the queue with `RequiresSession`) and pass a `configureMessage` that sets
`SessionId` from the order ID prefix, like `SessionsTests.SetSessionId`.

`ConsumerFailurePlan` works on delivery count only. T06 needs a per-message
plan (for example, fail only order 001 on delivery 1). Extend it without
changing `Always`, `Never` or the existing cases.

- `T05SessionConsumerAlwaysThrows`: one order on a session queue with
  `MaxDeliveryCount` 3, consumer always throws. Expect 3 deliveries and the
  message in the dead-letter queue with reason `MaxDeliveryCountExceeded`.
- `T06SessionConsumerThrowsOnceKeepsOrder`: orders 001 and 002 in one
  session, only 001 fails on its first delivery. Expect deliveries in order
  `001 (1)`, `001 (2)`, `002 (1)` and empty queue and dead-letter queue.

### Gap 8: health check edge cases (HealthChecks)

Runner change: add `bool RegistersBus => true` and
`void ConfigureBus(YetAnotherBusWrapperBuilder builder)` to
`IHealthChecksTestCase`. When `RegistersBus` is false, skip
`services.AddYetAnotherBusWrapper(...)`.

- `T08HealthChecksWithoutBusRegistration`: only
  `AddHealthChecks().AddYetAnotherBusWrapper()`. Expect the
  `InvalidOperationException` saying health checks require
  `AddYetAnotherBusWrapper`.
- `T09InstanceSuffix`: `UseInstanceSuffix` on the queue, the topic and the
  billing subscription, a fixed instance name through `ConfigureBus`, no
  entities. Expect `Unhealthy` with descriptions showing the suffixed entity
  names.

### Gap 3: instance name provider (EntityNames)

Runner change: add an `InstanceNameProviderSource` enum (`Instance`,
`Generic`, `Default`) and a default interface member returning `Instance`.
`Instance` keeps the current NSubstitute registration, `Generic` calls
`UseInstanceNameProvider<FixedInstanceNameProvider>()`, `Default` registers
nothing.

- `T09GenericProviderRegistration`: expect the queue name to use the suffix
  from `FixedInstanceNameProvider`.
- `T10DefaultProviderWithWebsiteInstanceId`: set `WEBSITE_INSTANCE_ID` to
  `" Website-Instance-01 "` and restore the old value in `finally`. Expect
  the suffix `website-instance-01`.
- `T11DefaultProviderMachineName`: no `WEBSITE_INSTANCE_ID`. Scrub the
  sanitized lowercase machine name to `{MachineName}` in the snapshot,
  because it differs between dev machines and CI.

Risk: the environment variable is process-wide and xUnit runs collections in
parallel. Only the default provider reads it, and only when
`UseInstanceSuffix` is on, which no other test combines. Clear or restore
the variable in `finally` and keep both cases in the EntityNames collection.

### Gap 1: custom serialization when consuming (new Serialization feature)

New folder `Features/Serialization/`. The runner sends through
`IMessageSender<OrderPlaced>` to a queue, consumes with
`RecordingConsumer<OrderPlaced>`, and records the sent order, the peeked
message (content type and body, captured before the consumer starts or from
a separate peek) and the delivered order.

New helper `Data/EnvelopeMessageSerializer.cs`: serializes to
`{"payload": <json>}` with content type `application/vnd.envelope+json` and
deserializes the payload back. Don't reuse the Sending feature's
`PlainTextMessageSerializer`; its `Deserialize` throws by design.

- `T01JsonSerializerOptionsRoundTrip`: `ConfigureJsonSerializerOptions` with
  `JsonNamingPolicy.SnakeCaseLower` and `JsonStringEnumConverter`. Expect a
  snake_case body with the status as a string and a delivered order equal to
  the sent one.
- `T02CustomSerializerRoundTrip`: `UseMessageSerializer<EnvelopeMessageSerializer>()`.
  Expect the envelope body and content type, and a delivered order equal to
  the sent one.
- `T03JsonSerializerOptionsMismatch`: send a camelCase JSON body directly
  through the emulator inspector while the consumer uses snake_case. Record
  what happens (deserialization error and dead-lettering, or a delivered
  order with default values) and keep the snapshot as documentation of that
  behavior.

### Gap 9: calling `AddYetAnotherBusWrapper` twice (new ServiceRegistration feature)

New folder `Features/ServiceRegistration/`. Each test case provides two
configure actions, one per `AddYetAnotherBusWrapper` call. The result records
the `IHostedService` registrations of type `YetAnotherBusWrapperHostedService`
(count), provisioned entity names, send outcomes, deliveries and any thrown
exception.

- `T01RegistrationsSplitAcrossCalls`: queue and queue consumer in the first
  call, topic and one subscription consumer in the second, all with
  `CreateOnStartup`. Expect one hosted service registration, all entities
  provisioned, and both messages delivered.
- `T02DisableHostedServicesInSecondCall`: queue and consumer in the first
  call, `DisableHostedServices()` in the second. Expect no hosted service
  registration, nothing provisioned, and a send to a pre-created queue that
  returns `Sent` with the message left in the queue.
- `T03SameMessageTypeInBothCalls`: `AddQueue<OrderPlaced>` in both calls
  with different logical names. Expect the "already registered"
  `InvalidOperationException`, which shows the calls share one registry.

## Order of work

The tickets in `issues/` follow this order: small interface additions first,
then runner changes, then new helpers and feature folders.

## Verification

- `dotnet build YetAnotherBusWrapper.slnx`
- `dotnet test` (Docker must be running for the emulator container)
- Confirm that no existing `.verified.txt` changed and that every new
  snapshot was reviewed.
