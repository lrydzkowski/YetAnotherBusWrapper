# Spec: Entra ID authentication with a token credential

Status: ready-for-agent

## Problem Statement

An application that uses YetAnotherBusWrapper can connect to a namespace only
through a connection string, which contains a shared access key. Teams that
run on Azure want to authenticate with a managed identity (or another Entra ID
identity) so that no key is stored in configuration, keys don't need rotating,
and access is granted through Azure role assignments. Today they can't do that
without dropping the library.

## Solution

Each queue and topic can name its namespace by host name and receive a
`TokenCredential` from the host instead of a connection string. The host
creates the credential (for example `ManagedIdentityCredential`,
`DefaultAzureCredential`, or `AzureCliCredential` for local development) and
sets it on the options. A separate administration credential can be given for
provisioning and existence health checks, so the runtime identity only needs
send and receive rights. Connection strings keep working unchanged, and each
entity chooses its own mode.

## User Stories

1. As an application developer, I want to connect a queue to its namespace with
   a managed identity, so that no shared access key is stored in my
   configuration.
2. As an application developer, I want to connect a topic to its namespace with
   a managed identity, so that publishing does not need a key.
3. As an application developer, I want a subscription to use its topic's
   namespace and credential automatically, so that I configure authentication
   once per topic.
4. As an application developer, I want to pass any Entra ID `TokenCredential`,
   so that I can use `DefaultAzureCredential` in Azure and `AzureCliCredential`
   on my machine with the same code.
5. As an application developer, I want to create the credential myself, so that
   I control which identity, client ID, and credential chain are used.
6. As an application developer, I want to forward a `TokenCredential` registered
   in DI into the options with one `Configure` call, so that all entities share
   one credential instance.
7. As an application developer, I want to set the namespace as a bare host name
   such as `example.servicebus.windows.net`, so that the setting matches what
   the Azure portal shows.
8. As an application developer, I want startup to fail when I set both a
   connection string and a namespace on one entity, so that the authentication
   mode is never ambiguous.
9. As an application developer, I want startup to fail when I set neither a
   connection string nor a namespace on an enabled entity, so that a missing
   setting is found before the first send.
10. As an application developer, I want startup to fail when I set a namespace
    without a credential, so that I learn about the missing credential
    immediately.
11. As an application developer, I want startup to fail when I set a credential
    together with a connection string, so that an ignored credential doesn't
    hide a configuration mistake.
12. As an application developer, I want startup to fail when the namespace
    contains `://` or `;`, so that a pasted URI or connection string is caught
    with a clear message.
13. As an application developer, I want validation errors to name the logical
    entity name and the option, so that I can find the wrong setting quickly.
14. As an application developer, I want a disabled entity to skip all
    authentication rules, so that I can leave its settings empty.
15. As an application developer, I want some entities on connection strings and
    others on credentials in one application, so that I can migrate one entity
    at a time.
16. As a platform engineer, I want to give the runtime identity only the Data
    Sender and Data Receiver roles, so that the application follows least
    privilege.
17. As a platform engineer, I want to set a separate administration credential
    for provisioning and existence health checks, so that only that identity
    needs the Data Owner role.
18. As a platform engineer, I want an administration connection string to
    override any credential for administration, so that an existing key-based
    provisioning setup keeps working after the runtime moves to a managed
    identity.
19. As an application developer, I want startup to fail when both an
    administration connection string and an administration credential are set,
    so that it is clear which one administration uses.
20. As an application developer, I want startup to fail when an administration
    credential is set without a namespace, so that the administration client
    always has a namespace to connect to.
21. As an application developer, I want entities that share a namespace and the
    same credential instance to share one client, so that my application opens
    one connection per namespace.
22. As an application developer, I want entities that use different credential
    instances to get separate clients, so that two identities are never mixed on
    one connection.
23. As an application developer, I want the client retry consistency check to
    apply to credential-based clients, so that conflicting retry options on a
    shared client are reported at startup as they are for connection strings.
24. As an application developer, I want the administration client retry check to
    apply to credential-based administration clients, so that provisioning
    retries behave predictably.
25. As an application developer, I want sending, consuming, sessions,
    provisioning, deletion on shutdown, and health checks to work the same in
    both modes, so that switching modes changes only the authentication
    settings.
26. As an application developer, I want existing applications that use
    connection strings to keep working without changes, so that upgrading the
    package is safe.
27. As an application developer, I want the README to explain the namespace and
    credential options, so that I can set them up without reading the source.
28. As a platform engineer, I want the README to list which role each operation
    needs, so that I can assign roles correctly.
29. As an application developer, I want the README to recommend registering one
    credential instance and reusing it, so that I don't open extra connections
    by accident.
30. As a library maintainer, I want the library to have no `Azure.Identity`
    dependency, so that hosts choose and version their credential types
    themselves.

## Implementation Decisions

- **Public options**: `QueueOptions` and `TopicOptions` get three properties:
  - `FullyQualifiedNamespace` (string): the namespace host name.
  - `Credential` (`TokenCredential` from Azure.Core): the credential for
    sending, receiving, and Peek health checks. It is also used for
    administration when no administration override is set.
  - `AdministrationCredential` (`TokenCredential`): optional credential for
    the administration client.

  `SubscriptionOptions` does not change. Subscriptions keep using their topic's
  settings.
- **Validation rules** (enabled queues and topics only; disabled entities skip
  them, as they do today):
  - Exactly one of `ConnectionString` or `FullyQualifiedNamespace` must be
    set.
  - `FullyQualifiedNamespace` requires `Credential`.
  - `Credential` is not allowed with `ConnectionString`.
  - `AdministrationCredential` requires `FullyQualifiedNamespace`.
  - `AdministrationConnectionString` and `AdministrationCredential` can't both
    be set.
  - `FullyQualifiedNamespace` must not contain `://` or `;`. The message says
    a host name is expected. The DNS suffix isn't checked, so sovereign clouds
    and custom domains work.

  The existing queue and topic validators report every failure, using the
  same message style and naming as today.
- **Administration client resolution**, from highest priority:
  1. `AdministrationConnectionString`, if set (allowed in either mode).
  2. `FullyQualifiedNamespace` with `AdministrationCredential`.
  3. The entity's main settings: `ConnectionString`, or
     `FullyQualifiedNamespace` with `Credential`.

  This replaces the current connection-string-only resolver for the
  administration client.
- **Client provider**: clients are keyed by a connection identity instead of
  a raw connection string. Connection strings are compared as today (ordinal).
  Credential connections are compared by the namespace and the credential
  instance (reference equality). The same key is used for the main client and
  the administration client. Credential clients are created with the SDK
  constructors that take a namespace and a `TokenCredential`, using the same
  retry options mapping as today.
- **Retry consistency validator**: it groups usages by the same connection
  identity for both the main and the administration client. Its error
  messages describe "the same connection" in terms that fit both modes.
- **Every caller that reads the connection settings** (sender factory,
  processor factory, provisioners, health checker) goes through one shared way
  of turning entity options into a connection identity, so the mode logic
  lives in one place.
- **No `Azure.Identity` reference**: the library depends only on Azure.Core
  types, which come through `Azure.Messaging.ServiceBus`. ADR 0003 records this
  in a consequence bullet.
- **Configuration binding**: `Credential` and `AdministrationCredential` can't
  be bound from configuration. Hosts set them with `Configure`, for example a
  `Configure` overload that takes a DI-registered `TokenCredential`.
  `FullyQualifiedNamespace` binds like any string option.
- **README**: a new "Authentication" section covers both modes, the
  validation rules, the administration resolution order, client sharing by
  credential instance, the DI forwarding pattern, and a role table:
  - Azure Service Bus Data Sender: sending.
  - Azure Service Bus Data Receiver: consuming and Peek health checks.
  - Azure Service Bus Data Owner: provisioning, deletion on shutdown, and
    existence health checks.

  The options reference lists the new properties.
- **Versioning**: the change only adds to the public API. Existing
  configurations behave the same.

## Testing Decisions

- Tests check behavior at the host boundary. They build a host with
  `AddYetAnotherBusWrapper`, start it, and verify the observable outcome
  (whether it started, the thrown exception, logs) with Verify snapshots.
  They don't check internal types such as the client provider or the
  connection identity.
- **Options validation**: new test cases in the existing `OptionsValidation`
  feature cover:
  - neither or both of `ConnectionString` and `FullyQualifiedNamespace`
  - a namespace without a credential
  - a credential with a connection string
  - an administration credential without a namespace
  - both administration options
  - a namespace containing `://` or `;`
  - a valid credential-based configuration
  - a disabled entity with invalid authentication settings

  Prior art: the existing missing connection string, invalid values, and
  disabled queue cases in that feature.
- **Client sharing**: new test cases in the existing `ClientSharing` feature
  observe sharing through the retry consistency check at host start:
  - same namespace, same credential instance, different retry options: start
    fails with the shared client error
  - same namespace, two credential instances, different retry options: no
    error
  - an administration credential case that mirrors the existing shared
    administration connection string case

  These cases use a fake `TokenCredential` and an unreachable namespace. They
  disable hosted services and provisioning so that nothing connects. Prior
  art: the different retry options cases and the shared administration
  connection string case in that feature.
- Existing connection string tests must pass unchanged. They show that the
  current behavior is kept.

## Out of Scope

- Live authentication against a real Azure namespace with a managed
  identity. The Service Bus emulator doesn't support Entra ID tokens, and a
  real namespace would need secrets in CI. This gap is accepted and documented.
- Building credentials from option values (for example a managed identity
  client ID string), and any `Azure.Identity` dependency.
- SAS token credentials (`AzureSasCredential`) and named key credentials
  (`AzureNamedKeyCredential`).
- Changes to the sample application, which runs against the emulator.
- A global authentication mode or a library-wide default credential.
- Applying configuration reloads to credentials, which ADR 0003 already
  excludes for all options.

## Further Notes

- The `GLOSSARY.md` entry **Namespace** was added for this feature. Spec and
  code wording should use "namespace" for the Service Bus container and
  "entity" for queues, topics, and subscriptions.
- `ServiceBusClient` connects lazily, so creating a client with a fake
  credential in tests shouldn't reach the network. Check this while
  implementing the client sharing cases.
