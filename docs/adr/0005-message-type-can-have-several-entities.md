---
status: accepted
---

# A message type can have several queues and topics

A message type can be registered for any number of queues and topics, which
replaces the rule in [ADR 0002](0002-message-type-is-the-entity-key.md).
A client can consume one message type from two topics on two namespaces, and the
old rule forced it to declare two identical types. Each sender is a keyed
service whose key is the logical entity name. The unkeyed
`IMessageSender<TMessage>` still resolves while the message type has exactly
one entity, so the common case needs no keys.

## Considered Options

- **Allow several entities for consuming only.** Rejected because registering
  a topic also registers a sender, so the library would still need a rule for
  which topic an unkeyed sender uses.
- **A new sender interface that takes the entity name per call.** Rejected
  because it adds a second way to send, and keyed services already solve the
  problem in the DI container.

## Consequences

- Each queue or topic still carries one message type.
- Resolving the unkeyed sender of a message type with several entities throws
  an error that lists the keys. Adding a second entity therefore breaks code
  that injects the unkeyed sender for that type. The error appears when the
  sender is resolved, not at startup.
- A consumer is registered in the callback of its queue or topic, so it never has
  to find its entity by message type.
- A queue and a topic with the same message type can't share a logical entity
  name, because their sender keys would collide.
