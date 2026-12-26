# Spec: Simpler registration API

Status: ready-for-agent

## Problem Statement

An application developer who uses YetAnotherBusWrapper has to repeat
themselves when registering entities:

- Connection settings, client retry options, and the transport type are set
  on every queue and topic, although entities on the same namespace share
  them. The sample application repeats its shared binding 11 times. Entities
  that share a client but have different values fail at startup.
- The entity name is required even when it equals the logical entity name.
- A consumer finds its queue or topic through the message type. The developer
  must register the entity first, repeat the message type, and pass the
  logical entity name when the message type has several entities.
- Startup provisioning is switched on entity by entity. In the sample, 14 of
  15 entities set it.
- The usual send call needs a named argument for the cancellation token,
  because the send options come first.

## Solution

The developer registers a namespace once, with its connection settings and
provisioning defaults. Queues and topics use the default namespace unless they
choose a named one. Everything that belongs to an entity, including its
consumers, is registered inside that entity's callback. The entity name
defaults to the logical entity name. Senders accept a cancellation token right
after the message.

A send-only queue then needs one line, and a queue with a consumer needs the
queue, the consumer, and any options that differ from the defaults.

This is a breaking change. It is made before `1.0.0`, and the old registration
methods are removed instead of being kept next to the new ones.

## User Stories

1. As an application developer, I want to set connection settings once per
   namespace, so that I don't repeat them on every queue and topic.
2. As an application developer, I want queues and topics to use the default
   namespace automatically, so that an application with one namespace needs no
   extra code per entity.
3. As an application developer, I want to register more namespaces by name, so
   that one application can work with several namespaces.
4. As an application developer, I want to choose a named namespace for a queue
   or topic, so that the entity connects to the right place.
5. As an application developer, I want a subscription to always use its
   topic's namespace, so that the two can't be configured apart.
6. As an application developer, I want to fill namespace options with the
   standard options builder, so that I can bind configuration, run code, or use
   registered services as I do for other options.
7. As an application developer, I want to set a token credential once on the
   namespace, so that all its entities use the same identity.
8. As a platform engineer, I want to set a separate administration connection
   string or credential on the namespace, so that the runtime identity doesn't
   need manage rights.
9. As an application developer, I want client retry options and the transport
   type to belong to the namespace, so that entities sharing a client can't
   have conflicting values.
10. As an application developer, I want each registered namespace to have its
    own client, so that I can predict how many connections my application
    opens.
11. As an application developer, I want to register the same Service Bus
    namespace under two names with different client settings, so that some
    entities can use another transport type or retry policy.
12. As an application developer, I want startup to fail when an enabled entity
    uses a namespace that isn't registered, so that I find the mistake before
    the first send.
13. As an application developer, I want that error to name the entity and the
    namespace, so that I can fix it quickly.
14. As an application developer, I want registering a namespace twice to
    throw, so that two parts of my application don't silently change each
    other's settings.
15. As an application developer, I want to register namespaces before or after
    the entities that use them, so that the order doesn't matter.
16. As an application developer, I want invalid namespace settings to be
    reported once, so that one mistake doesn't produce an error per entity.
17. As an application developer, I want namespace settings to be ignored when
    no enabled entity uses the namespace, so that I can leave the connection
    string empty in an environment where all entities are disabled.
18. As an application developer, I want to register a send-only queue or topic
    with only its message type and logical entity name, so that simple cases
    stay short.
19. As an application developer, I want to configure everything about an entity
    in one callback, so that I can read its whole setup in one place.
20. As an application developer, I want to register a queue's consumer inside
    the queue's callback, so that I don't repeat the message type.
21. As an application developer, I want to register subscriptions and their
    consumers inside the topic's callback, so that the code shows which topic
    they belong to.
22. As an application developer, I want the compiler to reject a consumer that
    handles another message type, so that I find the mistake while coding.
23. As an application developer, I want to register the same consumer class on
    several entities of one message type, so that I can reuse it without
    passing entity names.
24. As an application developer, I want options to stay standard named options,
    so that binding, configuring from services, and post-configuring still work.
25. As an application developer, I want named methods for changing outgoing
    messages and create options, so that I don't have to pass optional
    parameters.
26. As an application developer, I want a second consumer on one queue to be
    rejected, so that two consumers don't compete for its messages.
27. As an application developer, I want a second subscription with the same
    logical name on one topic to be rejected, so that names stay unique.
28. As an application developer, I want keyed and unkeyed senders to resolve as
    they do today, so that sending code doesn't change.
29. As an application developer, I want the entity name to default to the
    logical entity name, so that I don't write the same name twice.
30. As an application developer, I want a subscription's name to default to the
    name I give it on its topic, so that the topic name isn't part of it.
31. As an application developer, I want to set a different entity name in the
    options, so that names can differ between environments.
32. As an application developer, I want an entity name that is set but blank to
    fail validation, so that an empty configuration value isn't hidden by the
    default.
33. As an operator, I want the resolved entity name and namespace of each
    enabled entity logged at startup, so that I can spot an application that
    uses the wrong entity.
34. As an application developer, I want to turn on startup provisioning for a
    whole namespace, so that I don't set it on every entity.
35. As an application developer, I want an entity to override the namespace's
    provisioning default in either direction, so that I can handle exceptions.
36. As a platform engineer, I want to make provisioning failures stop startup
    for a whole namespace, so that all its entities follow one rule.
37. As a platform engineer, I want provisioning to stay off by default, so that
    a wrong name doesn't create an entity by accident.
38. As a platform engineer, I want deletion on shutdown to be set only on the
    entity, so that one namespace setting can't delete every entity.
39. As an application developer, I want to pass the cancellation token right
    after the message, so that the usual call needs no named argument.
40. As an application developer, I want the same for a collection of messages,
    so that both send calls look alike.
41. As a developer who tests application code, I want the sender interface to
    keep its two methods, so that my fakes don't grow.
42. As a developer who used the release candidate, I want a list of old and new
    API calls, so that I can upgrade without reading the source.
43. As a developer who used the release candidate, I want the upgrade notes to
    name changes the compiler can't catch, so that my entities don't move to
    another namespace unnoticed.
44. As a new user, I want the README, sample, and load tests to use only the
    new API, so that every example I find works.

## Implementation Decisions

### Namespace registration

- The bus builder gets `AddNamespace()` for the default namespace and
  `AddNamespace(name)` for a named one. Both return
  `OptionsBuilder<NamespaceOptions>`. A blank name is rejected.
- `NamespaceOptions` takes over these properties, with today's defaults, from
  the queue and topic options: `ConnectionString`,
  `AdministrationConnectionString`, `FullyQualifiedNamespace`, `Credential`,
  `AdministrationCredential`, `ClientRetry`, and `TransportType`. They are
  removed from `QueueOptions` and `TopicOptions`. An entity can't override
  them.
- `NamespaceOptions` also gets `CreateOnStartup` and
  `FailStartupOnProvisioningError`, both `false` by default.
- Queue and topic builders get `UseNamespace(name)`. Without it, the entity
  uses the default namespace. The choice is made in code only and has no
  matching option. Subscriptions have no such method.
- Registering a namespace twice throws `InvalidOperationException`. This
  includes calling `AddNamespace()` twice.
- Namespaces and entities can be registered in any order, also across several
  `AddYetAnotherBusWrapper` calls. The check that a namespace exists therefore
  runs at startup, not during registration.
- An enabled entity that uses an unregistered namespace fails startup. The
  message names the entity and the namespace, and says which call is missing.
  With hosted services turned off, the same error is thrown when the entity's
  client is first needed.
- The existing authentication, retry, and transport rules move to a namespace
  options validator, including the order in which administration settings
  apply. Messages name the namespace instead of the entity.
- Namespace options are validated only when at least one enabled entity uses
  the namespace.
- The library still doesn't reference `IConfiguration` or `Azure.Identity`,
  and it still reads options once.

### Clients

- Each registered namespace owns at most one `ServiceBusClient` and one
  administration client. Both are created when first needed.
- Clients are looked up by namespace registration. Comparing connection
  strings or credential instances to find a shared client is removed, and so
  is the validator that checks for equal client options.
- Registering the same connection under two names opens two connections. This
  is intended.
- The sender factory, processor factory, provisioners, and health checker all
  get their clients through the entity's namespace.

### Entity builders

- `AddQueue<TMessage>(logicalEntityName, configure)` and
  `AddTopic<TMessage>(logicalEntityName, configure)` take an optional callback
  and return the bus builder.
- The queue builder has `Options`, `UseNamespace`, `ConfigureMessage`,
  `ConfigureCreateOptions`, and `AddConsumer<TConsumer>()`. `AddConsumer`
  returns `OptionsBuilder<QueueConsumerOptions>`.
- The topic builder has `Options`, `UseNamespace`, `ConfigureMessage`,
  `ConfigureCreateOptions`, and
  `AddSubscription<TConsumer>(name, configure)`. The callback is optional and
  receives a subscription builder with `Options` and `ConfigureCreateOptions`.
- `Options` is the standard `OptionsBuilder<T>` for the entity's named options.
  Option names don't change: the logical entity name, or
  `<topic>/<subscription>` for a subscription.
- The queue and topic builders are generic in the message type, and `TConsumer`
  must implement `IMessageConsumer<TMessage>`.
- `AddQueueConsumer`, `AddTopicConsumer`, and the optional callback parameters
  of `AddQueue` and `AddTopic` are removed. The registry's lookup of an entity
  by message type is removed for consumers. The lookup for unkeyed senders
  stays.
- The existing rules for duplicate entities, sender keys, consumers, and
  subscriptions stay, with the same kind of error.
- A topic and all its subscriptions are registered in one place. A second
  module can't add a subscription to a topic registered elsewhere. The same
  applies to a queue and its consumer.

### Default entity names

- When `QueueName`, `TopicName`, or `SubscriptionName` is null, the logical
  entity name is used. For a subscription this is the name passed to
  `AddSubscription`, without the topic part.
- An empty or whitespace value still fails validation.
- Default names go through the same sanitizing, instance suffix, and length
  rules as configured names.
- At startup, before provisioning, the library logs one `Information` message
  per enabled entity with its kind, logical entity name, entity name, and
  namespace. An entity name that can't be resolved therefore fails startup,
  also for a send-only entity.

### Provisioning defaults

- `CreateOnStartup` and `FailStartupOnProvisioningError` become `bool?` on
  queue, topic, and subscription options. Unset means that the namespace value
  applies.
- A subscription inherits from its topic's namespace, not from its topic's own
  options.
- `DeleteOnShutdown` stays a plain `bool` on the entity.

### Sending

- The abstractions package gets two `SendAsync` extension methods on
  `IMessageSender<TMessage>`: one takes a message and a cancellation token, the
  other a collection and a cancellation token. They call the interface methods
  without send options.
- `IMessageSender<TMessage>` doesn't change, so existing calls still compile.

### Documentation

- A new ADR 0006, "Connection settings belong to a registered namespace",
  records the decision. The rejected option is entity-level overrides of
  inherited defaults, because they need merge rules, for example when the
  namespace sets a connection string and the entity sets a host name.
- ADR 0003 stays accepted. Its consequence about sharing values by binding two
  sections is changed to refer to ADR 0006.
- The README, sample application, and load tests move to the new API. Their
  configuration changes where the removed options were used.
- The README gets an upgrade section with the mapping below, which the release
  notes can reuse.

### Old and new API

- `AddQueue<M>(name)` followed by options calls: use `queue.Options` inside the
  `AddQueue<M>(name, queue => ...)` callback. Topics work the same way.
- `configureMessage` parameter: `ConfigureMessage` on the queue or topic
  builder.
- `configureCreateOptions` parameter: `ConfigureCreateOptions` on the queue,
  topic, or subscription builder.
- `AddQueueConsumer<C, M>()`: `AddConsumer<C>()` on the queue builder.
- `AddTopicConsumer<C, M>(name)`: `AddSubscription<C>(name)` on the topic
  builder.
- `queueLogicalEntityName` and `topicLogicalEntityName` parameters: no longer
  needed.
- Connection, retry, and transport options on an entity: the same options on
  `AddNamespace()` or `AddNamespace(name)`.
- An entity with its own connection: `UseNamespace(name)` on that entity.

The upgrade section must also name these changes, which the compiler can't
catch:

- A connection string left in an entity's configuration section is ignored,
  and the entity uses the default namespace.
- A missing entity name no longer fails startup.

## Testing Decisions

- A good test checks behavior a library user can observe: whether the host
  started, the thrown exception, logs, delivered messages, entities in the
  emulator, and health reports. It doesn't check registries, builders, or
  client dictionaries.
- There is one main seam, and it already exists: build a host with
  `AddYetAnotherBusWrapper`, run it against the emulator where needed, and
  compare the result with a Verify snapshot. No new seam is needed.
- Test cases hold all their data, and test classes hold only the mechanics, as
  in the existing features.
- Existing features cover the new behavior:
  - **RegistrationRules**: duplicate default and named namespaces, a namespace
    registered after its entity, a blank namespace name, a second consumer on a
    queue, and a duplicate subscription. Cases that check consumer lookup by
    message type are removed, because that behavior no longer exists.
  - **OptionsValidation**: authentication, retry, and transport rules on the
    namespace, one failure for a namespace with several entities, an
    unregistered namespace, an unused namespace with invalid settings, and a
    namespace whose entities are all disabled. A missing entity name now
    succeeds, and a blank one fails.
  - **ClientSharing**: several entities on one namespace use one connection,
    and two names for the same connection work with different transport and
    retry options. The cases for conflicting options are removed, because
    entities can no longer express that conflict.
  - **EntityNames**: default names for queues, topics, and subscriptions, with
    and without an instance suffix, a default name that needs sanitizing, and
    the startup log.
  - **Provisioning** and **TopicProvisioning**: values inherited from the
    namespace, and overrides in both directions, for each entity kind.
  - **SeveralEntities**: entities of one message type on two namespaces.
  - **DisabledEntities**, **HealthChecks**, and **TransportType**: existing
    behavior through the namespace.
  - **Sending** and **Batching**: the new extension methods.
- The WebSocket relay used by the transport tests only reports whether a
  WebSocket was accepted. Extend it to expose the count, so that client sharing
  tests can count connections.
- Existing tests that use internal connection types or call the client provider
  directly must be adapted or replaced with host-level cases. Don't add new
  tests at that level.
- Snapshots that contain host logs will change because of the startup log.
  Review those changes separately. Apart from it, the snapshots of unchanged
  behavior should stay the same, except for error messages that now name the
  namespace.
- The compile-time check of the consumer's message type has no automated test.
- Entra ID sign-in against a real namespace stays untested, as recorded in the
  managed identity spec.

## Out of Scope

- Keeping the old registration methods, also as obsolete methods.
- Adding a consumer or subscription to an entity registered elsewhere.
- Binding options automatically from configuration section names. ADR 0003
  rules this out.
- Choosing an entity's namespace through configuration.
- Turning on provisioning by default, and a namespace-level setting for
  deletion on shutdown.
- Changes to `IMessageConsumer<TMessage>`, `MessageContext`,
  `DeadLetterException`, keyed senders, serializers, and health check
  registration.
- Merging `QueueConsumerOptions` and `SubscriptionOptions`.

## Further Notes

- `GLOSSARY.md` already has the new meaning of **Logical entity name**. Use
  "namespace" only for the Service Bus container, and "registered namespace"
  where the text means the registration.
- The tickets are in `issues/`. They add the new API beside the old one, move
  the callers over in batches, and then remove the old API, so each ticket
  leaves the solution building. The final API is the one described in this
  spec. While both exist, entities with their own connection settings keep
  working.
- The README moves to the new API in one ticket, not a part at a time.
- These details were settled while writing the spec and not discussed
  beforehand:
  - `AddQueue` and `AddTopic` return the bus builder.
  - A blank entity name fails validation instead of using the default.
  - Startup logs are at `Information` level.
  - An entity name that can't be resolved fails startup for send-only entities.
