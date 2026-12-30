---
status: accepted
---

# Entity names are used as configured

The library uses a configured or default entity name exactly as written, and
fails startup when Service Bus wouldn't accept it. It used to remove every
character except ASCII letters, digits, and hyphens, and cut long names, with
only a warning. An application pointed at an existing `orders.v2` therefore used
`ordersv2`, and with `CreateOnStartup` it created that second entity.

## Considered Options

- **Keep changing names and log a warning.** Rejected because the application
  can send to and consume from the wrong entity while everything looks healthy.
- **Use explicit names as configured, but keep changing default names.**
  Rejected because setting `QueueName` to the logical entity name would then
  give a different entity than leaving it unset.

## Consequences

- The instance suffix is still sanitized, because it comes from the environment
  and not from the developer.
- The configured part of a name is still cut when the name fits the length limit
  on its own but not with the instance suffix.
- A logical entity name that isn't a valid entity name needs an explicit
  `QueueName`, `TopicName`, or `SubscriptionName`.
- Applications that relied on changed names must set the changed name
  explicitly when they upgrade. Otherwise they fail at startup or use a
  different entity.
