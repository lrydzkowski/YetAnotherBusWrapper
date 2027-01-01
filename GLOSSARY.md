# YetAnotherBusWrapper

A library that connects ASP.NET Core applications to Azure Service Bus: it
sends messages, consumes them, and provisions the entities they travel
through.

## Language

### Entities

**Namespace**:
The Service Bus container that holds entities and is the unit an
application connects to.
_Avoid_: server, instance, endpoint

**Entity**:
A queue, topic, or subscription in a Service Bus namespace.
_Avoid_: resource, channel, endpoint

**Logical entity name**:
The name an application uses to refer to an entity in its own options. The
entity name is built from it unless the options set a different name.
_Avoid_: key, alias

**Entity name**:
The actual name of an entity in the namespace: the configured name or the
logical entity name, followed by the instance suffix when one is used.
_Avoid_: path, address

**Instance**:
One running copy of an application on one host. It keeps its identity when its
process restarts.
_Avoid_: replica, node

**Process**:
One run of an instance, from start to stop. Two processes of one instance can
overlap during a restart.
_Avoid_: session, worker

**Instance suffix**:
A value appended to an entity name so that each process of an application gets
its own entity. An application can choose a value that stays the same for an
instance across restarts.
_Avoid_: machine name suffix, process name

**Disabled entity**:
An entity whose options turn it off: it is not provisioned, nothing
consumes from it, and sending to it fails unless the sender is best-effort.
_Avoid_: inactive, switched-off

**Provisioning**:
Creating entities when an application starts and, optionally, deleting
them when it stops.
_Avoid_: infrastructure management, entity creation

### Messages

**Message type**:
The .NET type of a message body. A message type can belong to several queues
and topics, and each queue or topic carries one message type.
_Avoid_: payload type, data type, TData

**Sender**:
The component that serializes messages of one message type and sends
them to one queue or topic.
_Avoid_: publisher, producer

**Best-effort sender**:
A sender that skips sending to a disabled entity and logs send failures
instead of raising them.
_Avoid_: fire-and-forget sender, safe sender

**Consumer**:
Application code that handles received messages of one message type from
a queue or subscription.
_Avoid_: handler, listener, receiver

**Correlation ID**:
An identifier that ties together the logs produced while one received
message is handled.
_Avoid_: operation ID, trace ID

### Failure handling

**Retry**:
A further delivery of a message after handling it failed, repeated until the
entity's max delivery count is reached or the message is dead-lettered. Handling
fails when the consumer fails, or when the dependency injection scope of the
message can't be created or disposed.
_Avoid_: abandon, requeue

**Dead-letter queue**:
The subqueue of a queue or subscription that holds messages that were
dead-lettered or whose handling failed on every allowed delivery.
_Avoid_: poison queue, error queue

**Dead-lettering**:
Giving up on a message at once by moving it to the dead-letter queue, without
further retries.
_Avoid_: rejecting, discarding

### Load testing

**Sender API**:
The load-tested application that accepts HTTP requests and sends messages to
the queue or the topic.
_Avoid_: publisher API, producer API

**Queue Consumer API**:
The load-tested application whose consumer handles messages from the queue.
_Avoid_: queue receiver API, queue listener

**Topic Consumer API**:
The load-tested application whose consumer handles messages from the topic's
subscription.
_Avoid_: topic receiver API, subscriber API

**Smoke test**:
A short check that a message sent through the Sender API reaches a consumer,
for both the queue and the topic.
_Avoid_: sanity test, health check

**Performance test**:
A load test that holds a constant request rate for one hour to measure
throughput and latency and to reveal resource growth.
_Avoid_: soak test, average load test, stress test

**End-to-end latency**:
The time from when the Sender API creates a message to when a consumer
starts handling it.
_Avoid_: delivery time, lag
