# 04: Test duplicate detection on topics

**What to build:** Extend the DuplicateDetection runner to send through a
topic and inspect a subscription, and add topic test cases. See "Gap 6",
DuplicateDetection part, in `.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `IDuplicateDetectionTestCase` has
  `ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue`.
- [x] For `Subscription`, the runner creates the topic with the window and
  one subscription, sends through the topic sender and peeks the
  subscription.
- [x] `T05TopicSameMessageIdInSeparateSends` expects only the first order in
  the subscription.
- [x] `T06TopicDuplicateDetectionOff` expects both orders in the
  subscription.
- [x] Existing DuplicateDetection snapshots are unchanged.
- [x] If the emulator doesn't deduplicate on topics, report it instead of
  changing the expectation.
- [ ] Optional, recommended to skip: topic cases for Batching and
  ScheduledEnqueue.

## Comments

- The emulator deduplicates on topics. With duplicate detection on, it
  forwards messages to subscriptions with a delay, so a peek right after
  sending returned no messages. The runner now sends a marker message
  straight to the topic, waits until it reaches the subscription and leaves
  it out of the result.
- The queue and topic cases use separate result records. The snapshot
  settings include null values, so nullable topic fields on the queue record
  would have changed the existing snapshots.
- The subscription is created through the emulator inspector right after
  host startup, because a registered topic consumer would drain it.
- Skipped the optional Batching and ScheduledEnqueue topic cases.
