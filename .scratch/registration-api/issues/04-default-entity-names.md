# 04: Default entity names to the logical entity name

**What to build:** A developer no longer has to set `QueueName`, `TopicName`,
or `SubscriptionName` when it equals the logical entity name. An operator can
see in the startup log which entity and namespace the application uses. See
"Default entity names" in `.scratch/registration-api/spec.md`.

**Blocked by:** 03 (Register a namespace once and use it for its entities)

**Status:** done

- [x] When the name option is null, the logical entity name is used. A
  subscription uses the name it was registered with, without the topic part.
- [x] An empty or whitespace name still fails validation.
- [x] Default names go through the same sanitizing, instance suffix, and length
  rules as configured names.
- [x] Before provisioning, the library logs one `Information` message per
  enabled entity with its kind, logical entity name, entity name, and namespace.
- [x] For an entity that still has its own connection settings, the message
  doesn't claim a registered namespace and never contains the connection string.
- [x] An entity name that can't be resolved fails startup, also for a send-only
  entity.
- [x] `EntityNames` cases cover default names for all three entity kinds, with
  and without an instance suffix, a default name that needs sanitizing, and the
  startup log.
- [x] The `OptionsValidation` cases for missing names now expect a successful
  start, and new cases cover blank names.
- [x] Snapshots that contain host logs are updated. The new log message is the
  only change in them.

## Comments

- `EntityOptionsStore` fills a null name after the options are created and
  validated, so senders, consumers, provisioning, and health checks all use the
  same default. A blank name fails validation with "has a blank QueueName, which
  must be a name or left unset."
- The new `StartupEntityLogger` runs after validation and before provisioning.
  The message ends with "uses the default namespace", "uses namespace 'x'", or
  "uses its own connection settings". It names the registered namespace, not its
  host name. Disabled entities aren't logged.
- An entity name that can't be resolved stops startup before anything is created
  or rolled back, even when `FailStartupOnProvisioningError` is off. Names
  resolved earlier in the same start are already logged by then.
- Three snapshots changed in more than the new log message, because the ticket
  requires it. `EntityNames` T12 and `Provisioning` T10 use names that can't be
  resolved, so their hosts now fail before the "Failed to create" and "Failed to
  delete" logs, and T10 no longer starts. In `TopicProvisioning` T09 the warnings
  about cut names now come before the "Created" messages. In all other existing
  snapshots with host logs, except the missing-name cases, a script confirmed
  that the new message is the only change.
- `ConfiguredName` was removed from the provisioned entities. It was only used
  to log names that can't be resolved, which no longer reach provisioning.
- New cases: `DefaultEntityNames` T01 to T08 in the `EntityNames` feature, and
  `OptionsValidation` T48 to T51 for blank names. `OptionsValidation` T02, T28,
  T29, T31, and T34 now expect a successful start. T34 was renamed to
  `T34MissingTopicNameInCallback`.
- The README still says that entity names are required. Ticket 06 updates it.
- Code review ran on standards and spec. It led to a case for a subscription name
  that can't be resolved, a clearer method name, and shorter comment lines.
- The Release build has no warnings and all 323 tests passed. The suite was run
  in parts, one process per emulator collection.
- Changes are left uncommitted, as requested for this run.
