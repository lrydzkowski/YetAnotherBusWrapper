# 05: Set provisioning defaults on the namespace

**What to build:** A developer turns on startup provisioning, and optionally
failing startup on provisioning errors, once for a namespace. Single entities
can override either setting. See "Provisioning defaults" in
`.scratch/registration-api/spec.md`.

**Blocked by:** 03 (Register a namespace once and use it for its entities)

**Status:** done

- [x] `NamespaceOptions` has `CreateOnStartup` and
  `FailStartupOnProvisioningError`, both `false` by default.
- [x] The same two options on queues, topics, and subscriptions are `bool?`.
  Unset means that the namespace value applies.
- [x] A subscription inherits from its topic's namespace, not from its topic's
  own options.
- [x] An entity can override the namespace value in both directions.
- [x] For an entity that still has its own connection settings, unset means
  `false`, as today.
- [x] `DeleteOnShutdown` is unchanged, and the namespace has no such option.
- [x] `Provisioning` and `TopicProvisioning` cases cover inherited values and
  both override directions for each entity kind, and a provisioning failure with
  the namespace setting on and off.
- [x] Existing provisioning cases keep their results.

## Comments

- The internal `ProvisioningSettingsResolver` combines the entity value with the
  namespace value. The provisioners call it only for enabled entities. An entity
  with its own connection has no namespace, so its unset values are `false`.
- The inherited values are not written back to the entity options.
- New cases are in two new test classes, so the existing cases didn't need new
  members: `NamespaceQueueDefaults` T01 to T08 in the `Provisioning` feature and
  `NamespaceTopicDefaults` T01 to T15 in `TopicProvisioning`. No existing
  provisioning case or snapshot changed.
- Known limit, not changed: when a host has one consumer on an existing
  subscription and one on a missing subscription, and stops right after it
  started, `StopAsync` can throw a `TimeoutException` ("object drain") after 10
  seconds. It happened repeatedly against the emulator while the consumers
  stopped, and not when the test waited 3 seconds before stopping. This ticket
  doesn't change the consumer code. It wasn't tested against a real namespace.
  The new cases don't combine the two kinds of subscription.
- Code review ran on standards and spec and found no violations. It led to cases
  for topics with their own connection, one place for finding a subscription's
  namespace, and a shared test helper in `TestCaseScope`.
- The README still describes the options as entity-only. Ticket 06 updates it.
- The Release build has no warnings and all 346 tests passed. The suite was run
  in parallel parts. Markdownlint isn't installed, so it wasn't run on this file.
- Changes are left uncommitted, as requested for this run.
