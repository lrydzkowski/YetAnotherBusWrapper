# 07: Move the messaging and lifecycle tests to the new API

**What to build:** The tests for messaging and entity lifecycle run through the
new registration API, which proves that it supports all existing behavior. See
"Testing Decisions" in `.scratch/registration-api/spec.md`.

**Blocked by:** 03 (Register a namespace once and use it for its entities).
Preferably done after 04, because both can touch the same snapshots.

**Status:** done

- [x] These features use entity callbacks and registered namespaces: `Batching`,
  `BestEffortSending`, `ConsumerProcessing`, `Consuming`, `Correlation`,
  `DisabledEntities`, `DuplicateDetection`, `EntityNames`, `HealthChecks`,
  `Lifecycle`, `OptionsReload`, `Provisioning`, `RetriesAndDeadLettering`,
  `ScheduledEnqueue`, `Sending`, `Serialization`, `Sessions`,
  `SeveralEntities`, `Shutdown`, `TopicConsuming`, and `TopicProvisioning`.
- [x] They use no old registration method and no entity-level connection, retry,
  or transport option.
- [x] No test case is removed and no assertion is weakened.
- [x] Snapshots change only where a message now names a namespace. List every
  changed snapshot with the reason.
- [x] Test cases still hold all their data, and test classes only the mechanics.

## Comments

- Most features register the default namespace through the new
  `TestCaseScope.ConfigureNamespace`. It always sets the administration
  connection string, which ten features didn't set before. `OptionsReload` binds
  the namespace from its own configuration section.
- In `BestEffortSending`, `DisabledEntities`, and `HealthChecks`, the queue uses
  the default namespace and the topic uses namespace `events`. Some cases need
  invalid settings for only one of them. These settings, such as the empty
  connection strings and the failing credential of `HealthChecks` T14, are now
  set on the namespace by the test case.
- `SeveralEntities` cases register their consumers through
  `RegisterQueueConsumer` and `RegisterTopicConsumer`.
- Four cases tested behavior that only the old API has. They keep their numbers,
  and their results are the same except for the namespace in the log:
  - `SeveralEntities` T08 is now `T08OneConsumerForQueueAndTopic`. It no longer
    tests finding the entity by message type. Ticket 09 removes that lookup.
  - `NamespaceQueueDefaults` T08 and `NamespaceTopicDefaults` T13 are now
    `T08OwnNamespace` and `T13OwnNamespace`. Their entities use namespace `own`
    instead of their own connection settings.
  - `DefaultEntityNames` T05 uses namespace `own` in the same way.
- Until ticket 09, no case tests that entities with their own connection ignore
  the provisioning defaults of the default namespace. `Namespaces` T06 and
  `OptionsValidation` T47 still cover entities with their own connection.
- For ticket 09: the `EntityBuilders` cases still set connections on entities,
  and neither this ticket nor ticket 08 names that feature.
- 151 snapshots changed, all for one reason: the startup log said "uses its own
  connection settings" and now names the namespace. The expected text was
  replaced before the test run, so any other difference would have failed a
  test. The changed snapshots, by test class and test case number:
  - `BatchingTests`: 001 to 014
  - `BestEffortSendingTests`: 001 to 009
  - `ConsumerProcessingTests`: 001 to 007
  - `ConsumingTests`: 001 to 003
  - `CorrelationTests`: 001 to 003
  - `DisabledEntitiesTests`: 001 to 003
  - `DuplicateDetectionTests`: 001 to 006
  - `EntityNamesTests`: 001 to 011
  - `DefaultEntityNamesTests`: 005
  - `LifecycleTests`: 001 to 005 and 007 to 011
  - `OptionsReloadTests`: 001 and 002
  - `ProvisioningTests`: 001 to 009 and 011
  - `NamespaceQueueDefaultsTests`: 008
  - `RetriesAndDeadLetteringTests`: 001 to 018
  - `ScheduledEnqueueTests`: 001 and 002
  - `SendingTests`: 001 to 011
  - `SerializationTests`: 001 to 003
  - `EntitySerializerTests`: 004 to 009
  - `SessionsTests`: 001 to 005
  - `SeveralEntitiesTests`: 001 to 008
  - `ShutdownTests`: 001 and 002
  - `TopicConsumingTests`: 001 to 003
  - `TopicProvisioningTests`: 001 to 012
  - `NamespaceTopicDefaultsTests`: 013
- Code review ran on standards and spec. It found two lines over 120 characters,
  which are fixed. Its suggestions to share the namespace registration of the
  three features with two namespaces, to move more registrations into separate
  methods, and to rename namespace `own` were not applied.
- The Release build has no warnings and all 346 tests passed, the same number as
  before. No library code changed.
- Changes are left uncommitted, as requested for this run.
