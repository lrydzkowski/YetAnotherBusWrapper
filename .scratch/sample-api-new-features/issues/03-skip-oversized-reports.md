# 03: Skip oversized reports

**What to build:** An application developer can choose which reports in a
`POST /reports` request are oversized and whether the sender skips them. With
skipping on, the response shows `PartiallySent` or `Skipped` and the positions
of the skipped reports. With skipping off, the response is a problem with the
sender's error message.

The server generates the large content, so the HTTP request stays small.
Requests without the new fields behave as before.

See the "Reports" section and user stories 32-37 and 40 in
`.scratch/sample-api-new-features/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] The request has an optional list of zero-based positions to make
  oversized and an optional flag that sets
  `SendOptions.SkipOversizedMessages`.
- [x] The body of an oversized report is larger than 1 MB, so it exceeds the
  batch limit on the Standard and Premium tiers.
- [x] Normal reports have no generated content in their message body.
- [x] Validation returns 400 for positions outside the requested count,
  duplicate positions, and more than five positions.
- [x] With skipping on, the endpoint returns the send result with its status
  and `OversizedMessageIndexes`.
- [x] With skipping off, an oversized report returns 409 with the exception
  message.
- [x] Skipping works together with the scheduled enqueue delay.
- [x] The HTTP request file has requests for partially sent reports, fully
  skipped reports, and the failure without skipping.
- [x] The sample README describes the new fields and the possible results. It
  says that reports before an oversized one may already be sent when skipping
  is off.
- [x] With hosted services disabled and a placeholder connection string, the
  running sample returns 400 for each kind of invalid position.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists the `PartiallySent`, `Skipped`, and 409 results against a
  real namespace as not run.

## Comments

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The new request fields are `oversizedPositions` and `skipOversizedMessages`.
  The second one has the same name as the `SendOptions` property.
- The generated text is 1,048,576 characters long. With the rest of the JSON,
  the body is larger than 1 MB. All oversized reports in a request share one
  string, which limits memory use.
- `Content` is omitted from JSON when it is null, so `GET /received` shows
  normal reports as before.
- The endpoint returns 409 for every `InvalidOperationException` from the
  sender, as the audit endpoint does. A disabled reports queue therefore also
  returns 409 instead of 500.
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker. They ran before the last edit, which omits a null `Content`. That
  edit is in the sample, which the test project doesn't reference.
- The sample ran with hosted services disabled and a placeholder connection
  string. `POST /reports` returned 400 for a position equal to `count`, a
  negative position, duplicates, and six positions.
- A throwaway program, since deleted, ran the sample against the emulator with
  a 256 KB batch limit. Only the reports and audit queues were registered as
  they are; the other queues and topics were disabled. The results were `Sent`
  without the new fields, `PartiallySent` with indexes 1 and 3, `Skipped` with
  indexes 0 and 1, and 409 with the exception message. The report before the
  oversized one was consumed in the 409 case. With skipping and an 8-second
  delay, the remaining reports arrived when they were due.
- markdownlint passed for the sample README and this ticket.
- The code review found no standards violations and no missing requirements. It
  noticed the null `content` in `GET /received`, which is fixed.

Checks not run, because they need a real namespace:

- `PartiallySent` for some oversized reports with skipping on.
- `Skipped` for all oversized reports with skipping on.
- 409 for an oversized report with skipping off.
