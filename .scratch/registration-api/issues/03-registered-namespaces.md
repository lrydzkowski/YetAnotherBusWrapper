# 03: Register a namespace once and use it for its entities

**What to build:** A developer registers a namespace once with its connection,
retry, and transport settings, and queues and topics use it. An application
with several namespaces registers them by name and picks one per entity. See
"Namespace registration" and "Clients" in `.scratch/registration-api/spec.md`.

Entities that set their own `ConnectionString` or `FullyQualifiedNamespace`
keep working exactly as today, including client sharing between them. This
transition rule is removed in ticket 09, so keep it in one place.

**Blocked by:** 02 (Register consumers and subscriptions inside their entity)

**Status:** done

- [x] `AddNamespace()` and `AddNamespace(name)` return
  `OptionsBuilder<NamespaceOptions>`. A blank name is rejected.
- [x] `NamespaceOptions` has the connection, credential, administration,
  `ClientRetry`, and `TransportType` options, with today's defaults.
- [x] The queue and topic builders have `UseNamespace(name)`. Without it, the
  entity uses the default namespace. A subscription uses its topic's namespace.
- [x] Registering a namespace twice throws `InvalidOperationException`, also for
  the default namespace and across `AddYetAnotherBusWrapper` calls.
- [x] A namespace can be registered before or after its entities.
- [x] An enabled entity that uses an unregistered named namespace fails startup
  with a message that names the entity, the namespace, and the missing call.
  With hosted services turned off, the error is thrown when the client is first
  needed.
- [x] When the default namespace is missing and the entity has no connection of
  its own, the old error for missing connection settings may stay until ticket
  09.
- [x] Authentication, retry, and transport rules apply to namespace options.
  Messages name the namespace, and an invalid namespace with several entities is
  reported once.
- [x] Namespace options are validated only when an enabled entity uses the
  namespace.
- [x] Each registered namespace creates at most one `ServiceBusClient` and one
  administration client, when first needed. Two names for the same connection
  have separate clients and may use different retry and transport settings.
- [x] Sending, consuming, provisioning, deletion on shutdown, and health checks
  work through the namespace.
- [x] The WebSocket relay in the test project exposes its connection count.
  Client sharing cases use it to show that entities on one namespace share a
  connection.
- [x] Host-level cases cover the rules above and entities of one message type on
  two namespaces.
- [x] ADR 0006, "Connection settings belong to a registered namespace", is
  written, with entity-level overrides as the rejected option. ADR 0003's
  consequence about shared values refers to it.
- [x] Existing tests pass without changes.

## Comments

- The transition rule is in the internal `EntityNamespaceResolver`. A queue or
  topic that sets its own `ConnectionString` or `FullyQualifiedNamespace` uses
  that connection, even if it also calls `UseNamespace`. Any other entity uses
  its registered namespace, and connection settings left on the entity, such as
  `TransportType` or `Credential`, are ignored.
- `ServiceBusClientProvider` and `SharedClientOptionsValidator` now serve only
  entities with their own connection, so ticket 09 can delete them.
- `CreateOnStartup` and `FailStartupOnProvisioningError` on the namespace are
  left to ticket 05.
- The missing `AddNamespace(name)` call is reported by an
  `InvalidOperationException` from the hosted service, not by options
  validation, because options validation also runs with hosted services off. A
  best-effort sender logs this error and returns a failed result, as it does for
  other send errors.
- New cases: `Namespaces` T01 to T07 (a new feature), `OptionsValidation` T36 to
  T47, `RegistrationRules` T33 to T38, and `ServiceRegistration` T07 to T09.
  Client sharing and two namespaces for one message type are in `Namespaces`,
  because the existing `ClientSharing` and `SeveralEntities` classes set a
  connection on every entity. The emulator has one namespace, so the two
  namespaces in the tests are two WebSocket endpoints of one emulator.
- Code review found that a send-only entity read its namespace options at the
  first send, so a configuration reload could change its connection. The options
  are now read at startup, and `Namespaces` T07 covers it.
- Known limits, not changed: the namespace validator creates queue and topic
  options again to see whether they are enabled, as the consumer validators
  already do. If a queue or topic with its own connection has invalid options,
  an unused invalid default namespace is reported beside it. This ends with
  ticket 09.
- The Release build has no warnings and all 311 tests passed. No existing test
  case or snapshot changed.
- Changes are left uncommitted, as requested for this run.
