# 07: Test custom serialization when consuming

**What to build:** A new `Features/Serialization/` feature that sends and
consumes with configured JSON options and with a replaced serializer. See
"Gap 1" in `.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] New `SerializationTests` with interface, generator and runner that
  records the sent order, the peeked message and the delivered order.
- [x] New `EnvelopeMessageSerializer` test helper that serializes and
  deserializes.
- [x] `T01JsonSerializerOptionsRoundTrip`, `T02CustomSerializerRoundTrip` and
  `T03JsonSerializerOptionsMismatch` as described in the spec.

## Comments

- The runner sends with a host that has no consumer, peeks the queue, then
  starts a second host with the consumer. That way the peeked message is
  captured before it is consumed.
- T03 doesn't fail. With snake_case, `orderId` doesn't match `order_id`, so
  `OrderId` is delivered as null. `quantity` and `status` are single words,
  so they match and keep their values. Nothing is logged or dead-lettered.
- The library default options already include `JsonStringEnumConverter`, so
  T01 adding another one doesn't change the output.
