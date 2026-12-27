# 05: Test retries and dead-lettering on session queues

**What to build:** Extend the RetriesAndDeadLettering runner to use a session
queue and add session failure test cases, including message order after a
failure. See "Gap 7" in `.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `IRetriesAndDeadLetteringTestCase` has `bool SessionsEnabled => false`;
  when true the consumer enables sessions and messages get a `SessionId`.
- [x] `ConsumerFailurePlan` can fail a specific message on a specific
  delivery, and `Always`, `Never` and existing cases behave as before.
- [x] `T05SessionConsumerAlwaysThrows` expects 3 deliveries and the message
  dead-lettered with reason `MaxDeliveryCountExceeded`.
- [x] `T06SessionConsumerThrowsOnceKeepsOrder` expects deliveries
  `001 (1)`, `001 (2)`, `002 (1)` and empty queue and dead-letter queue.
- [x] Existing RetriesAndDeadLettering snapshots are unchanged.
- [x] If the emulator doesn't keep session order after abandon, report it
  instead of changing the expectation.

## Comments

- The emulator keeps session order after abandon. Order 002 was delivered
  only after order 001 was redelivered and completed.
- `ConsumerFailurePlan` has an optional `FailingOrderId`. When it is null,
  every message follows the delivery-count rule, so `Always`, `Never` and
  `new(1)` behave as before. The property is marked with Argon's
  `JsonProperty(NullValueHandling = Ignore)` so it doesn't appear in the
  existing RetriesAndDeadLettering and Correlation snapshots.
- `SessionsEnabled` isn't added to the result record, because it would change
  the existing snapshots. The session shows up as `SessionId: order` in each
  delivery context.
