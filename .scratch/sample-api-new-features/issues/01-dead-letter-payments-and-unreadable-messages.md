# 01: Dead-letter invalid payments and unreadable messages

**What to build:** An application developer can compare dead-lettering with
retries in the payments scenario. A payment with an amount of zero or less goes
to the dead-letter queue on its first delivery, with a reason and a
description. The simulated failures still show retries.

The sample's custom serializer treats unreadable bodies like the built-in one:
it dead-letters them at once instead of letting them be retried.

See the "Payments and the custom serializer" section and user stories 29-31
and 40 in `.scratch/sample-api-new-features/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] The payments consumer throws `DeadLetterException` with the reason
  `InvalidAmount` and a description when the amount is zero or negative.
- [x] The amount check runs before the simulated failures.
- [x] `POST /payments` still accepts invalid amounts, so that the consumer
  rejects them.
- [x] Payments with a valid amount succeed or are retried as before.
- [x] The sample's custom serializer throws `DeadLetterException` with the
  reason `DeserializationFailed` when a body is empty, null, or malformed.
- [x] The HTTP request file has a request with an invalid amount.
- [x] The sample README describes dead-lettering next to retries and says where
  to find the reason and description.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists the checks that need a real namespace as not run:
  dead-lettering an invalid payment, and an unreadable body with the custom
  serializer turned on.

## Comments

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The dead-letter descriptions contain no message content or exception text,
  which follows ADR 0004.
- The custom serializer repeats the built-in serializer's error handling
  instead of delegating to it, so that developers can copy it (user story 31).
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker.
- A throwaway program, since deleted, called the consumer and the serializer
  directly. Amounts 0 and -1 threw `InvalidAmount`, including with simulated
  failures set. Valid amounts succeeded or failed as before. Empty, null, and
  malformed bodies threw `DeserializationFailed`.
- The sample started with hosted services disabled, a placeholder connection
  string, and the custom serializer turned on. `GET /received` returned an
  empty list. `POST /payments` with amount 0 got past the endpoint and failed
  only when connecting to the placeholder namespace.
- markdownlint passed for the sample README and this ticket.
- The code review found no code defects. It found a wrong queue name in the
  README's portal instructions and two wording issues, which are fixed.

Checks not run, because they need a real namespace:

- Dead-lettering an invalid payment.
- Dead-lettering an unreadable body with the custom serializer turned on.
