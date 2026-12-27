# 01: Introduce a connection identity for entity options

**What to build:** Every part of the library that connects to a namespace
gets its main connection and its administration connection for a queue or
topic from one internal place, instead of reading the raw connection string
fields and calling the administration connection string resolver itself. This
covers the sender factory, processor factory, provisioners, health checker,
client provider, and client retry consistency validator. The client provider
and the retry consistency validator key clients by this connection identity.
At this stage it only represents connection strings, compared ordinally as
today. Behavior doesn't change. This is the prefactor that lets ticket 02 add
credential-based connections in one place. See the spec in
`.scratch/managed-identity/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] One internal component resolves the main and administration connection for
  queue and topic options. Subscriptions use their topic's connection.
- [x] The client provider shares clients and administration clients by
  connection identity, with the same sharing results as today.
- [x] The client retry consistency validator groups usages by connection
  identity, and its error messages are unchanged.
- [x] No caller reads `ConnectionString` or `AdministrationConnectionString`
  directly to create a client.
- [x] The public API doesn't change.
- [x] All existing integration tests pass with unchanged snapshots.

## Comments

- Added `src/YetAnotherBusWrapper/Connections/`: `ServiceBusConnection`
  (internal record holding the connection string; record equality compares it
  ordinally, as the old `StringComparer.Ordinal` keys did), `EntityConnections`
  (`Main` and `Administration`), and the static `EntityConnectionResolver` with
  `Resolve(QueueOptions)` and `Resolve(TopicOptions)`. Subscriptions resolve
  through their topic's options.
- Removed `AdministrationConnectionStringResolver`. Its whitespace fallback to
  the main connection string now lives in `EntityConnectionResolver`.
- `ServiceBusClientProvider.GetClient` and `GetAdministrationClient` now take a
  `ServiceBusConnection`, and the retry consistency validator keys usages by
  it. Error messages are unchanged.
- Decision: kept the resolver static, like the resolver it replaces, because
  it is a pure function of the options. Ticket 02 can extend it in place.
- Decision: `ServiceBusConnection.ToString()` returns the type name so that the
  connection string (and its key) can't leak through a formatted key. Both
  review axes raised this.
- No new tests: this is a behavior-preserving refactor, and the spec says tests
  don't check internal types such as the connection identity. The existing
  `ClientSharing` and `AdministrationClientRetry` tests cover the sharing
  semantics.
- Checks: `dotnet build` succeeded with 0 warnings. `dotnet test` passed
  128/128 with no snapshot changes. The CI workflows have no lint step.
- Code review found nothing blocking. One judgement call is left for ticket 02:
  callers still pass `Resolve(options).Main` together with
  `options.ClientRetry`. A provider overload that takes the options could
  remove that repetition.
