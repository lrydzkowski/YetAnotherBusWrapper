# 02: Connect queues and topics with a namespace and token credential

**What to build:** An application developer can connect a queue or topic to
its namespace by setting `FullyQualifiedNamespace` and a host-created
`TokenCredential` in `Credential`, instead of a connection string.
Subscriptions use their topic's settings. Each entity chooses its mode, so
connection string and credential entities can be mixed in one application.

Clients are shared by namespace and credential instance (reference equality),
and the client retry consistency check applies to them. In credential mode,
the administration client uses the main credential unless
`AdministrationConnectionString` is set, which still takes priority.

Startup validation catches mistakes in authentication settings. The README
documents the new mode. The library doesn't reference `Azure.Identity`. See
the spec in `.scratch/managed-identity/spec.md` and ADR 0003.

**Blocked by:** 01 (Introduce a connection identity for entity options)

**Status:** done

- [x] `QueueOptions` and `TopicOptions` have `FullyQualifiedNamespace` and
  `Credential`. `SubscriptionOptions` is unchanged.
- [x] Validation fails when an enabled queue or topic sets neither or both of
  `ConnectionString` and `FullyQualifiedNamespace`.
- [x] Validation fails when `FullyQualifiedNamespace` is set without
  `Credential`.
- [x] Validation fails when `Credential` is set with `ConnectionString`.
- [x] Validation fails when `FullyQualifiedNamespace` contains `://` or `;`,
  with a message saying a host name is expected.
- [x] Disabled entities skip all of these rules.
- [x] Validation messages name the logical entity name and the option, in the
  existing style.
- [x] Sending, consuming (including sessions), provisioning, deletion on
  shutdown, and both health check kinds use credential-based clients in
  credential mode.
- [x] Entities with the same namespace and the same credential instance share
  one client. Different credential instances get separate clients.
- [x] The client retry consistency check reports different retry options on a
  shared credential-based client. It reports nothing for separate credential
  instances.
- [x] In credential mode, the administration client uses
  `AdministrationConnectionString` if set, otherwise the namespace and
  `Credential`.
- [x] No `Azure.Identity` package reference is added.
- [x] New `OptionsValidation` test cases cover each rule above, a valid
  credential configuration, and a disabled entity with invalid authentication
  settings.
- [x] New `ClientSharing` test cases cover a shared credential instance with
  different retry options (start fails) and two credential instances with
  different retry options (no error). They use a fake `TokenCredential` and an
  unreachable namespace, with nothing connecting.
- [x] The README has an "Authentication" section with both modes, the validation
  rules, client sharing by credential instance, the DI forwarding `Configure`
  pattern, and the role table (Data Sender, Data Receiver, Data Owner). The
  options reference lists the new properties.
- [x] Existing integration tests pass with unchanged snapshots.

## Comments

- Added `ConnectionStringConnection` and `TokenCredentialConnection` as
  subclasses of the internal `ServiceBusConnection` record. Each one creates
  its own `ServiceBusClient` and `ServiceBusAdministrationClient` with the
  SDK constructors (the namespace plus `TokenCredential` overloads exist in
  Azure.Messaging.ServiceBus 7.21.0). `EntityConnectionResolver` picks the
  mode, so the mode logic is in one place. `AdministrationConnectionString`
  still takes priority in both modes.
- Credential connections are equal when the namespace matches
  (case-insensitive, since host names are) and the credential is the same
  instance (`ReferenceEquals`, so a credential type that overrides `Equals`
  can't merge clients).
- Decision: when neither `ConnectionString` nor `FullyQualifiedNamespace` is
  set, the message stays "X 'name' requires ConnectionString." so that the
  existing snapshot (OptionsValidation case 1) is unchanged, as the ticket
  requires. If `Credential` is set without either value, the message is
  "requires FullyQualifiedNamespace when Credential is set." (case 20).
- Decision: the retry consistency messages keep their existing wording for
  connection strings. For credential connections they say "namespace and
  credential instance". This keeps the existing snapshots unchanged.
- Decision: the namespace check doesn't echo the value in the message,
  because a pasted connection string would leak its key into logs.
- Decision: the `ClientSharing` credential cases (6 and 7) don't call
  `DisableHostedServices`, which differs from the spec's testing note. With
  hosted services turned off, the retry check only runs when the first client
  is created, and that needs a send to `client-sharing.invalid`. These cases
  keep the hosted service, so the startup check runs. They register no
  consumers or subscriptions, set `CreateOnStartup = false`, and skip sends
  through a new `IClientSharingTestCase.SendsMessages` flag. Nothing
  connects. The credential is an NSubstitute substitute, following the repo's
  test-double library.
- No credential test case includes a subscription. Subscriptions resolve
  through their topic's options, so they follow the topic's mode.
- ADR 0003 already had the `Azure.Identity` consequence bullet in the working
  tree. No package reference was added.
- Not done (judgement calls from review, left for later): a
  `ServiceBusClientProvider` overload that takes entity options would remove
  the repeated `EntityConnectionResolver.Resolve(options).Main` at call sites.
- Checks: `dotnet build` succeeded with 0 warnings. The full `dotnet test`
  run passed 138/138 before the review fixes. After the fixes, the full run
  passed 138 of 139. The one failure was new case 20, which had no snapshot
  yet. After its snapshot was accepted, the `OptionsValidation` and
  `ClientSharing` classes passed 27/27. No existing snapshot changed.
  `markdownlint` passes on README.md and this ticket.
- Code review (standards and spec) found no hard violations. Applied:
  clearer message for a credential without a namespace, renamed the test flag
  to `SendsMessages`, and moved the send block into a helper.
