# 02: Report a deliberately disabled queue as healthy

**What to build:** An application developer sees that a queue disabled on
purpose doesn't degrade the overall health status. The disabled audit queue
reports `Healthy` through `DisabledHealthStatus`, and the README explains how
to get the default `Degraded` back.

The README's list of errors that stop the application matches the current
library rules again.

See the "Audit" and "Documentation" sections and user stories 38, 39, and 41
in `.scratch/sample-api-new-features/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] The audit queue sets `DisabledHealthStatus` to `Healthy` in
  configuration and stays disabled.
- [x] `POST /audit` still returns 409.
- [x] The README says that the audit queue reports `Healthy` and that removing
  the setting brings back `Degraded`.
- [x] The README's error list no longer says that a second queue or topic for a
  message type fails.
- [x] The error list covers duplicate logical entity names, a consumer without
  an entity name for a message type with several entities, invalid
  authentication settings, and the current rules for shared clients.
- [x] Every entry in the error list was checked against the library's
  registration and validation code.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists the `GET /health` result against a real namespace as not
  run.

## Comments

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The error list also covers rules that the ticket doesn't name, such as a
  queue and a topic that share a message type and a logical entity name. User
  story 41 asks for a list that matches the current rules.
- The list leaves out two failures that aren't registration or options
  validation rules: provisioning errors with `FailStartupOnProvisioningError`,
  and an entity name or instance suffix without letters or digits.
- `appsettings.json` had LF line endings in the working tree and now has CRLF.
  Git normalizes line endings, so the diff shows only the new setting.
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker.
- The sample ran with hosted services disabled and a placeholder connection
  string. The `audit` entry of `GET /health` was `Degraded` before the setting
  was added and `Healthy` after. `POST /audit` returned 409 both times. The
  overall status was `Unhealthy`, because the other entities couldn't connect.
- Every entry in the error list was compared with the registry, the options
  validators, and the shared client validator.
- markdownlint passed for the sample README and this ticket.
- The code review found no wrong entries in the list. Its wording suggestions
  for the README were applied, except shortening the list to links, because
  this ticket asks for the entries.

Checks not run, because they need a real namespace:

- `GET /health` with every enabled entity reachable, which should give an
  overall status of `Healthy`.
