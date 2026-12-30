---
status: accepted
---

# The instance suffix is unique per process by default

By default, the instance suffix is a random value generated for each process. It
used to be `WEBSITE_INSTANCE_ID` or the machine name, which stay the same across
restarts. When a host starts a new process before it stops the old one, both
processes then used the same subscription. They competed for its messages, and
the old process could delete the subscription while the new one was using it.

The suffix mainly serves broadcast subscriptions that invalidate an in-memory
cache. A new process starts with an empty cache, so it doesn't need messages sent
before it started.

## Considered Options

- **Keep the stable suffix and drop `DeleteOnShutdown` from the broadcast
  example.** Rejected because overlapping processes would still compete for
  messages, so each could miss invalidations.
- **Keep the stable suffix as the default and make the per-process one
  optional.** Rejected because the documented use of the suffix would then be
  wrong unless the developer knows about the overlap.

## Consequences

- `EnvironmentInstanceNameProvider` is public and keeps the old behavior for
  applications that need a name that survives restarts.
- With the default provider, a queue with an instance suffix gets a new name on
  each restart, and messages left in the old queue are not consumed.
- A process that crashes leaves its entities behind. `AutoDeleteOnIdle` removes
  them, and the library logs a warning when it creates such an entity without
  it.
- Entities can't be created in advance under the default suffix.
- The provider applies to the whole application, so one application can't mix
  per-process and stable suffixes.
