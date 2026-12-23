---
status: accepted
---

# Consumers dead-letter a message by throwing DeadLetterException

A consumer that throws gets a retry, and Service Bus dead-letters the message
after `MaxDeliveryCount` deliveries. That rule from
[ADR 0001](0001-consumer-failures-retry-until-max-delivery-count.md) still
applies to every exception except one: when a consumer or serializer throws
`DeadLetterException`, the library moves the message to the dead-letter queue
at once, with the reason and description from the exception.

## Considered Options

- **A `DeadLetterAsync` method on `MessageContext`.** Rejected because a
  consumer could call it and then keep working, or throw a different
  exception. It would also turn `MessageContext` from plain data into an object
  with behavior.
- **Configured rules that map exception types to dead-lettering.** Rejected
  because the consumer already knows which failures are permanent, and it can
  catch and rethrow in one place.

## Consequences

- The built-in JSON serializer throws `DeadLetterException` for a body that is
  empty, null, or malformed, so these messages are no longer retried.
- Failures in a custom `IMessageSerializer` are retried unless it throws
  `DeadLetterException`. A custom serializer may do I/O, so its failures can
  be temporary.
- Only a directly thrown `DeadLetterException` counts. One nested inside
  another exception is retried.
- The library never copies exception text into the dead-letter description,
  because the text could contain sensitive data. The consumer chooses what to
  write.
- Successful messages are still completed by the Azure SDK processor.
