# 02: Register consumers and subscriptions inside their entity

**What to build:** A developer can register a queue or topic with a callback
that holds its whole setup: options, outgoing message changes, create options,
and consumers or subscriptions. The message type is written once. The old
registration methods keep working beside the new ones until ticket 09. See
"Entity builders" in `.scratch/registration-api/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] `AddQueue<TMessage>(name, configure)` and
  `AddTopic<TMessage>(name, configure)` accept a builder callback and return the
  bus builder.
- [x] The callback is required for now, because an optional one would make
  `AddQueue<TMessage>(name)` ambiguous with the old method. Ticket 09 makes it
  optional.
- [x] The queue builder has `Options`, `ConfigureMessage`,
  `ConfigureCreateOptions`, and `AddConsumer<TConsumer>()`, which returns
  `OptionsBuilder<QueueConsumerOptions>`.
- [x] The topic builder has `Options`, `ConfigureMessage`,
  `ConfigureCreateOptions`, and `AddSubscription<TConsumer>(name, configure)`
  with an optional callback. The subscription builder has `Options` and
  `ConfigureCreateOptions`.
- [x] `TConsumer` is constrained to `IMessageConsumer<TMessage>`.
- [x] `Options` is the standard options builder, with the same option names and
  startup validation as today.
- [x] One consumer class can be registered on several entities of the same
  message type without passing entity names.
- [x] Duplicate entities, a second consumer on a queue, and a duplicate
  subscription on a topic throw the same kind of error as today.
- [x] Keyed and unkeyed senders resolve as they do today.
- [x] The old and new methods share one implementation, so ticket 09 only has to
  delete the old entry points.
- [x] Host-level cases show that a queue and a topic registered this way are
  provisioned, send, and consume, and that `ConfigureMessage` and
  `ConfigureCreateOptions` take effect.
- [x] Existing tests pass without changes.

## Comments

- New public types: `QueueBuilder<TMessage>`, `TopicBuilder<TMessage>`, and
  `SubscriptionBuilder`. The shared implementation is the internal
  `EntityRegistrar`, which the old methods also call.
- Repeated `ConfigureMessage` and `ConfigureCreateOptions` calls add up and run
  in order, like `Configure` on an options builder.
- `ConfigureMessage`, `ConfigureCreateOptions`, and `AddSubscription` return
  their builder. The spec doesn't say what they return.
- While both APIs exist, a second argument that fits both overloads, such as
  `null` or `_ => { }`, may be ambiguous. No call in the repository does this,
  and ticket 09 removes the problem.
- New cases: `EntityBuilders` T01 to T03, `RegistrationRules` T28 to T32, and
  `OptionsValidation` T32 to T35. Existing cases and snapshots are unchanged.
- Code review found that a rejected registration still had its options
  validated at startup. This is fixed, and `OptionsValidation` T35 covers it.
- Review suggestions not applied: sharing small test helpers between
  `EntityBuilders`, `SeveralEntities`, and `TopicProvisioning`, and removing
  the nullable callbacks from the registration records and `MessageSender`.
- The Release build has no warnings and all 283 tests passed.
- Changes are left uncommitted, as requested for this run.
