# 02: Test topic best-effort, topic provisioning and lock renewal

**What to build:** Topic and subscription versions of scenarios that are
tested only on queues, in features whose runners already support them. See
"Gap 6" in `.scratch/integration-test-gaps/spec.md` (BestEffortSending,
TopicProvisioning and ConsumerProcessing parts).

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [x] BestEffortSending `T07MissingTopic` expects `Failed` with no message IDs
  and an Error log saying 0 of 1 messages were sent to topic 'orders'.
- [x] TopicProvisioning `T11TopicProvisioningFailureFailsStartup` expects
  `StartAsync` to throw, a topic creation error log and no entities.
- [x] TopicProvisioning `T12TopicProvisioningFailureContinuesStartup` expects
  the host to start and stop and records the subscription outcome.
- [x] ConsumerProcessing `T06SubscriptionLockRenewedByDefault` and
  `T07SubscriptionLockRenewalDisabled` mirror queue cases T04 and T05.
- [x] Existing snapshots in these features are unchanged.

## Comments

Implemented. T12 records that both subscriptions fail to be created when the
topic is missing; no topic exists afterwards.

T12 was flaky at first (1 failure in 4 runs). The subscription processors
start against the missing topic and log `Receive` errors in the background,
so their presence in the snapshot depended on timing. The TopicProvisioning
runner now drops `ConsumerProcessor` logs, the same way `HealthChecksTests`
drops `DefaultHealthCheckService` logs. No existing TopicProvisioning
snapshot contained `ConsumerProcessor` logs. After the change T12 passed 5
runs in a row.
