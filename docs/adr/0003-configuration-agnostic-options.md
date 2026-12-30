# The library is configuration agnostic

The library never references `IConfiguration` and reads no files or
configuration sections. It defines its own options types with one named
instance per logical entity name, and returns an `OptionsBuilder<T>` from each
registration. It creates each named instance once at startup, validates that
instance, and keeps it for the life of the service provider. The host chooses
how to fill the options: `.Bind(section)`, `.Configure(...)`, or environment
variables. Options are validated with `ValidateOnStart`.

## Consequences

- Entities share connection settings through a registered namespace, as
  described in
  [ADR 0006](0006-connection-settings-belong-to-a-registered-namespace.md).
  The host still chooses how to fill the namespace options. Other shared values
  are set by binding two sections in the host, not by a library convention.
- Entra ID authentication takes a `TokenCredential` instance that the host
  creates and sets on the options. The library does not reference
  `Azure.Identity` and does not build credentials from option values such
  as a managed identity client ID.
- The instance suffix comes from a replaceable `IInstanceNameProvider`. The
  default one generates a value for each process, as described in
  [ADR 0008](0008-instance-suffix-is-unique-per-process-by-default.md). The
  optional `EnvironmentInstanceNameProvider` reads `WEBSITE_INSTANCE_ID` and the
  machine name. These are environment lookups, not configuration.
- Configuration reloads are not applied. Senders, processors, provisioning
  and deletion on shutdown all use the values read at startup, so changing
  options requires restarting the app.
