# 01: Add SendAsync overloads that take a cancellation token

**What to build:** A developer can call `SendAsync(message, cancellationToken)`
on any `IMessageSender<TMessage>`, for one message or a collection, without a
named argument. See "Sending" in `.scratch/registration-api/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] The abstractions package has two `SendAsync` extension methods on
  `IMessageSender<TMessage>`: one takes a message and a cancellation token, the
  other a collection and a cancellation token.
- [x] Both call the matching interface method without send options and pass the
  token on.
- [x] `IMessageSender<TMessage>` is unchanged, and existing calls compile and
  resolve to the same methods as before.
- [x] The extension methods are visible with the namespace import that the
  sender interface already needs.
- [x] Host-level cases in the `Sending` and `Batching` features cover both
  methods, including a cancelled token.

## Comments

- The methods are in `MessageSenderExtensions` in the
  `YetAnotherBusWrapper.Abstractions` namespace. They throw
  `ArgumentNullException` when the sender is null.
- `SendAsync(message, default)` still calls the interface method, because
  `default` is read as null send options. The result is the same.
- New cases: `Sending` T10 and T11 (one message), `Batching` T13 and T14
  (collection). T11 and T14 pass a cancelled token. Every case in both
  features now sets `SendWithTokenOnly` and `CancelSend`.
- A temporary program, not kept in the repository, confirmed which method is
  called for existing call styles, lists, arrays, collection expressions,
  derived messages, and `IMessageSender<object>`.
- The README, sample, and load tests still use the named argument. Ticket 06
  covers them.
- The Release build has no warnings and all 271 tests passed. Code review
  found one comment line over 120 characters, which is fixed. Its suggestions
  to share the small cancelled-token helper between test classes and to
  replace the send flags with an enum were not applied, to keep the change
  small and consistent with existing tests.
- Changes are left uncommitted, as requested for this run.
