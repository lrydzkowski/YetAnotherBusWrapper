---
status: accepted
---

# Connection settings belong to a registered namespace

An application registers each Service Bus namespace once, with
`AddNamespace()` for the default one and `AddNamespace(name)` for the others.
The connection, credential, administration, client retry, and transport
settings are options of the namespace. A queue or topic uses the default
namespace unless it calls `UseNamespace(name)`, and a subscription uses the
namespace of its topic. Each registered namespace owns at most one client and
one administration client.

Before this, every queue and topic had its own connection settings. The host
repeated them for each entity, and the library compared connection strings and
credential instances to find entities that could share a client. Entities that
shared a client but had different client options failed at startup.

## Considered Options

- **Entity-level overrides of inherited defaults.** Rejected because they need
  merge rules. For example, if the namespace sets a connection string and the
  entity sets a host name, the library must decide whether the entity replaces
  the connection string or conflicts with it.

## Consequences

- An entity that needs another connection, retry policy, or transport type
  needs another registered namespace.
- Registering the same connection under two names opens two connections.
- Namespaces and entities can be registered in any order, so the check that a
  namespace exists runs at startup. If hosted services are turned off, it runs
  when the client of the entity is first needed.
- Namespace options are validated only when an enabled entity uses the
  namespace. An invalid namespace is reported once, not once per entity.
- An entity's namespace is chosen in code, not in its options.
