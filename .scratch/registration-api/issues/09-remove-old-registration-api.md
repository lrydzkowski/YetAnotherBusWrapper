# 09: Remove the old registration API

**What to build:** The library has one way to register namespaces, entities,
and consumers. A send-only queue or topic takes one line. See
`.scratch/registration-api/spec.md`.

**Blocked by:** 06 (Move the README, sample, and load tests to the new API),
07 (Move the messaging and lifecycle tests to the new API), 08 (Move the
validation, registration, and client tests to the new API)

**Status:** done

- [x] The old `AddQueue` and `AddTopic` methods, `AddQueueConsumer`, and
  `AddTopicConsumer` are removed.
- [x] The callback of the new `AddQueue` and `AddTopic` is optional, and a case
  covers a send-only entity registered without it.
- [x] `QueueOptions` and `TopicOptions` no longer have connection, credential,
  administration, `ClientRetry`, or `TransportType` options.
- [x] The transition rule for entities with their own connection is removed.
  Every enabled entity needs a registered namespace.
- [x] A missing default namespace fails startup with a message that names the
  entity and says to call `AddNamespace()`. A case covers it, also with hosted
  services turned off.
- [x] The shared-client options validator, client lookup by connection string or
  credential instance, and consumer lookup by message type are removed. The
  lookup for unkeyed senders stays.
- [x] Only the old-API cases listed in ticket 08 are deleted, with their
  snapshots.
- [x] No unused code or test helpers from the old API remain.
- [x] The README, sample, and load tests contain no old API outside the upgrade
  section, and the README examples match the final methods.
- [x] The whole solution builds and all tests pass.

## Comments

- The internal `EntityNamespaceResolver` is gone. Each queue, topic, and
  subscription registration now returns its own namespace name, and a
  subscription returns the one of its topic.
- A missing default namespace is reported as "Queue 'orders' uses the default
  namespace, which isn't registered. Call AddNamespace() to register it."
  `OptionsValidation` T45, renamed to `T45QueueWithUnregisteredDefaultNamespace`,
  covers startup. The new `Namespaces` T08 covers a queue and a topic with hosted
  services turned off. Both failed before the library was changed.
- The new `EntityBuilders` T04 covers a send-only queue and topic without a
  callback.
- `EntityConnectionResolver` and `EntityConnections` were renamed to
  `NamespaceConnectionResolver` and `NamespaceConnections`, because only
  namespaces have a connection now.
- `ServiceBusConnection` and its subclasses are classes instead of records. They
  don't need equality any more, and a class doesn't print its values in
  `ToString`. The override and its two tests, which ticket 08 left to this
  ticket, were therefore removed.
- Deleted cases are the ones listed in ticket 08, with their snapshots, plus
  `EntityConnectionResolverTests` and `ServiceBusConnectionTests`. The check in
  `NamespaceConnectionResolver` for incomplete settings stays but has no test,
  because validation rejects these settings first.
- The `EntityBuilders` cases, which no earlier ticket moved, now register the
  default namespace. Their three snapshots changed only in the startup log
  message.
- Cases that passed an empty callback only to reach the new methods now pass
  none. `OptionsValidation` T34 keeps its callback, because it tests one.
- ADR 0006 no longer mentions the transition rule, and ADR 0005 no longer says
  that a consumer names its entity. The README, sample, and load tests needed no
  change. The README snippets that use the bus or application builder were
  compiled against the built library, except the old-API example in the upgrade
  section.
- Code review ran on standards and spec. It led to restoring the callback of T34,
  removing null checks left from the optional callback parameters, and a
  parameter rename in `OptionValueRules`. Its other suggestions were not applied:
  dropping the `Namespace` prefix from the `ClientSharing` test classes, sharing
  the wording for default and named namespaces, and adding the entity kind to
  the registrations.
- The Release build has no warnings and all 319 tests passed (347 before, minus
  30 deleted, plus 2 new). The suite was run in parallel parts, one process per
  emulator collection.
- Changes are left uncommitted, as requested for this run.
