# 01: Handle administration client creation failures like other provisioning failures

**What to build:** when the administration client of a namespace can't be
created, for example because its connection string is malformed, the library
treats it as a provisioning failure of each affected entity. Startup follows
`FailStartupOnProvisioningError`. Shutdown and startup rollback log each failed
deletion and continue with the next entity. Queues, topics, and subscriptions
behave the same, and each error log names the entity. See the
[spec](../spec.md) for the decisions and the full test cases.

**Blocked by:** None (can start immediately)

**Status:** done

Tests:

- [x] The six test cases from the spec exist and run through the built host
      against the Service Bus emulator, following the existing provisioning
      tests.
- [x] The tests are written before the fix. Cases 1, 4, and 5 are confirmed to
      fail without it, and the result is recorded under `## Comments`.
- [x] The topic and subscription are created in advance wherever a subscription
      consumer starts, so that the snapshots are stable.

Behavior with a malformed administration connection string:

- [x] With `FailStartupOnProvisioningError` off, the host starts and stops, and
      one creation error is logged for each entity.
- [x] With `FailStartupOnProvisioningError` on, for the namespace or for one
      entity, the creation error of that entity is logged and startup throws the
      original SDK exception.
- [x] On shutdown, one deletion error is logged for each `DeleteOnShutdown`
      entity and the host stops without an exception.
- [x] A `DeleteOnShutdown` queue in a valid namespace is deleted even when a
      queue in a malformed namespace is registered before it.
- [x] During startup rollback, deletion errors are logged and the original
      startup error is rethrown.

Constraints:

- [x] The administration client is requested when a provisioned entity first
      uses it. Each registered namespace still has at most one.
- [x] The provisioning runner, its log messages, the public API, the options,
      and the README are unchanged.
- [x] No existing snapshot changed.
- [x] `dotnet build YetAnotherBusWrapper.slnx` and `dotnet test` pass, with
      Docker running for the emulator.

## Comments

### 2026-12-27: Implemented

The tests are in `Features/AdministrationClientFailures`. The snapshots were
written from the spec and run before the fix. All six cases failed:

- Case 1: startup threw `FormatException`. No creation error was logged.
- Cases 2 and 3: startup threw `FormatException` as expected, but no creation
  error was logged.
- Case 4: stopping the host threw `FormatException`. No deletion error was
  logged.
- Case 5: stopping the host threw `FormatException`, and the queue in the valid
  namespace was not deleted.
- Case 6: no creation or deletion error was logged for the queue. The hosted
  service logged that the startup rollback failed.

With the fix, all six pass. `dotnet build YetAnotherBusWrapper.slnx` has no
warnings.

The first full `dotnet test` run had one failure out of 383, in
`ShutdownTests` case 5 (`T05EntityDeletionTimeoutElapsed`). The subscription
list read after the stop lacked `billing`, but the logs matched the snapshot,
including the failed deletion. Three reruns of that class and a second full run
(383 passed) did not reproduce it. The cause was not found.
