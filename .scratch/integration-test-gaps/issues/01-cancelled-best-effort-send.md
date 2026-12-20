# 01: Test cancelling a best-effort send

**What to build:** A BestEffortSending test case that sends to an enabled
best-effort queue with an already-cancelled token. It proves that
cancellation is not turned into a `Failed` result. See "Gap 5" in
`.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `IBestEffortSendingTestCase` has `bool CancelSend => false`, and the
  runner passes a cancelled token to the queue `SendAsync` when it is true.
- [x] `T06CancelledSendToBestEffortQueue` expects an
  `OperationCanceledException`, no "Failed to send" error log and an empty
  queue.
- [x] Existing BestEffortSending snapshots are unchanged.
