# Spec: Handle administration client creation failures

Status: ready-for-agent

## Problem Statement

An application can give a namespace a malformed administration connection
string, for example through a typo in a deployment setting. The library then
fails to create the administration client. That failure bypasses the error
handling for provisioning, so the library breaks two rules that its README
states:

- With `FailStartupOnProvisioningError` set to `false`, which is the default,
  a provisioning failure should be logged and startup should continue. Instead,
  startup fails.
- Deletion failures should be logged and never stop shutdown. Instead, the
  first one is thrown from the stop of the hosted service, and the remaining
  `DeleteOnShutdown` entities are not deleted. This includes entities in other,
  correctly configured namespaces. It happens when `CreateOnStartup` is off, or
  when startup continued past the failure.

In both cases no log names the entity that was being provisioned.

The Azure SDK rejects these strings when the client is constructed. The version
used by the project throws `FormatException` for text that isn't a connection
string, and `ArgumentException` for one without a key.

## Solution

A failure to create the administration client is handled like any other
provisioning failure of the entity:

- **Creation with `FailStartupOnProvisioningError` set to `false`:** an error is
  logged for each entity and startup continues.
- **Creation with `FailStartupOnProvisioningError` set to `true`:** an error is
  logged for the entity and startup fails with the original exception.
- **Deletion on shutdown:** an error is logged for each entity and deletion
  continues with the next one.
- **Deletion during startup rollback:** an error is logged for each entity and
  the original startup error is rethrown.

The existing log messages are used, so each error names the entity kind, the
logical entity name, and the entity name.

## User Stories

1. As an application developer, I want startup to continue when the
   administration connection string is malformed and
   `FailStartupOnProvisioningError` is `false`, so that an application whose
   entities already exist can still send and consume.
2. As an application developer, I want startup to fail when
   `FailStartupOnProvisioningError` is `true`, so that I find a broken setting
   at deployment.
3. As an application developer, I want the original SDK exception to be
   rethrown, so that I can see what is wrong with the connection string.
4. As an application developer, I want the same behavior for queues, topics,
   and subscriptions, so that I don't have to learn exceptions to the rule.
5. As an application developer, I want an entity's own
   `FailStartupOnProvisioningError` to override the namespace value for this
   failure too, so that I can mark only the important entities as required.
6. As an operator, I want an error log for each entity that couldn't be
   created, so that I know which entities are affected.
7. As an operator, I want an error log for each entity that couldn't be
   deleted, so that I can remove it by hand.
8. As an operator, I want shutdown to finish without an exception when only
   deletion fails, so that a clean stop isn't reported as a crash.
9. As an operator, I want entities in a correctly configured namespace to be
   deleted when another namespace is broken, so that one bad setting doesn't
   leave unrelated entities behind.
10. As an operator, I want a startup rollback to report the error that caused
    it, so that a deletion failure doesn't hide the cause.
11. As an operator, I want existence health checks to keep reporting
    `Unhealthy` for a namespace whose administration client can't be created,
    so that monitoring shows the problem while the application runs.
12. As an application developer with valid settings, I want provisioning to
    behave as it does today, so that I can upgrade without changes.
13. As an application developer, I want each registered namespace to keep
    using at most one administration client, so that the fix doesn't add
    connections.
14. As a library maintainer, I want the behavior to match the README, so that
    the documented contract can be trusted.

## Implementation Decisions

- The provisioned queue, topic, and subscription receive a function that
  returns the administration client, instead of the client itself. They call it
  when they check existence, create, or delete.
- These operations already run inside the error handling of the provisioning
  runner. The runner, its log messages, and the provisioning candidate don't
  change.
- The three provisioners pass a function that asks the entity client provider
  for the client. The namespace client provider still creates and caches the
  client, so each registered namespace keeps at most one, as
  [ADR 0006](../../docs/adr/0006-connection-settings-belong-to-a-registered-namespace.md)
  requires.
- Moving the construction of the provisioned entity into the runner's error
  handling was rejected. The error logs would then need the entity kind and
  names from another source.
- The public API and the options don't change.
- The main connection string is used for administration when no separate
  administration setting exists, so the fix covers it too. This changes one
  case: a send-only application with a malformed `ConnectionString`,
  `CreateOnStartup` on, and `FailStartupOnProvisioningError` off now starts,
  logs the error, and fails on the first send. Before, it failed at startup.
  This follows the documented contract. An application with an enabled consumer
  still fails at startup, because its consumer needs the main client.

## Testing Decisions

- **Seam:** the built host. Tests register entities through
  `AddYetAnotherBusWrapper`, start and stop the host against the Service Bus
  emulator, and check the result. This seam exists and no other is needed.
- A good test here checks what an application can observe: whether the host
  started and stopped, the thrown exception, the logs, and which entities exist
  in the namespace. It doesn't check when or how the client is created.
- **Prior art:** the provisioning tests and the namespace default tests for
  queues and topics. Follow their structure: test cases that hold all their
  data, a generator, and a verified snapshot of the result. Each test case class
  has a description comment and an `// Expect:` comment.
- Use a valid `ConnectionString` and a malformed
  `AdministrationConnectionString`, so that consumers can start.
- Create the topic and subscription in advance wherever a subscription consumer
  starts. Otherwise the processor logs errors about a missing entity at
  unpredictable times and the snapshot becomes unstable.

Test cases:

1. A queue, a topic, and a subscription with `CreateOnStartup` on and
   `FailStartupOnProvisioningError` off. Expect the host to start and stop, with
   one creation error for each entity.
2. The same setup with `FailStartupOnProvisioningError` on. Expect startup to
   throw `FormatException` after one creation error, for the queue.
3. `FailStartupOnProvisioningError` off on the namespace and on for one topic.
   Expect a creation error for the queue, then one for the topic, and startup to
   throw `FormatException`.
4. A queue, a topic, and a subscription with `CreateOnStartup` off and
   `DeleteOnShutdown` on. Expect the host to stop without an exception, with one
   deletion error for each entity, and all entities still present.
5. Two namespaces, where the first is malformed and the second is valid. Each
   has an existing queue with `DeleteOnShutdown` on, and the queue of the
   malformed namespace is registered first. Expect a deletion error for the
   first queue, and the second queue to be deleted.
6. A queue with `CreateOnStartup`, `FailStartupOnProvisioningError`, and
   `DeleteOnShutdown` all on. Expect a creation error, a deletion error from the
   rollback, and `FormatException` as the thrown exception.

Cases 1, 4, and 5 must fail without the fix. Existing snapshots must not
change.

## Out of Scope

- Validating the format of connection strings in options validation. It would
  fail startup regardless of `FailStartupOnProvisioningError`.
- Changing how a malformed connection string affects senders and consumers.
- Changing health checks. They already report `Unhealthy` for this failure.
- Changing the defaults of `CreateOnStartup`, `DeleteOnShutdown`, or
  `FailStartupOnProvisioningError`.
- Retrying the creation of a client. The settings don't change while the
  application runs.

## Further Notes

- The gap was found while reviewing `develop` against `master`. It exists on
  both branches, so it isn't a regression.
- The behavior was found by reading the code. The SDK exceptions were confirmed
  by calling the client constructor. The failing startup and shutdown were not
  reproduced with a running host, so write the tests first.
- The README needs no change, because the fix makes the library match it.
- The work fits in one ticket. The code change is small, and the tests cover
  all three entity kinds together.
- Verify with `dotnet build YetAnotherBusWrapper.slnx` and `dotnet test`. Docker
  must be running for the emulator.
