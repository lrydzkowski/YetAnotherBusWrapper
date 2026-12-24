# 06: Use a separate identity for administration

**What to build:** A platform engineer can give the invoices queue a second
Entra ID identity for administration. That identity handles provisioning,
deletion on shutdown, and existence health checks. The runtime identity then
needs only Data Sender and Data Receiver.

The second identity is optional. Without it, the runtime identity handles
administration as before.

See the "Invoices and the Entra ID connection" section and user stories 6 and
18-20 in `.scratch/sample-api-new-features/spec.md`.

**Blocked by:** 05 (Send invoices over an Entra ID connection)

**Status:** done

- [x] The `ServiceBusEntraId` section has `AdministrationClientId` and
  `AdministrationClientSecret`. Both are empty in the committed settings.
- [x] When both are set, the invoices queue gets a second
  `ClientSecretCredential` as `AdministrationCredential`, in the same tenant as
  the runtime credential.
- [x] When both are empty, `AdministrationCredential` isn't set.
- [x] When only one is set, startup fails with a message that names the missing
  setting and contains no secret value.
- [x] These checks don't run when the invoices queue is disabled.
- [x] The README describes the optional identity, has user secrets commands for
  both values, and lists the roles for a setup with one identity and a setup
  with two.
- [x] With hosted services disabled, the running sample confirms these cases:
  it starts with both values and with neither, and it fails with only one.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists provisioning and health checks with a separate identity
  in a real namespace as not run.

## Comments

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The administration credential is a lazy keyed `TokenCredential` singleton. The
  runtime credential stays unkeyed. The queue options resolve the second one
  only when the queue is enabled and both administration values are set.
- `EntraIdOptionsValidator` checks the pair. If a required setting is missing
  too, startup reports both errors.
- A value that contains only whitespace counts as empty, as it does for the
  required settings.
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker.
- The sample ran with hosted services disabled and placeholder values:
  - It started with both administration values and with neither.
  - With only one, startup failed and named the missing setting. This was
    checked for each of the two values.
  - With the queue disabled and only one value set, it started, and
    `POST /invoices` returned 409.
  - The placeholder secrets never appeared in the output.
- A temporary program outside the repository read the resolved queue options.
  With both values, `AdministrationCredential` was a second
  `ClientSecretCredential` with the same tenant ID and the administration client
  ID. With neither, and with the queue disabled, it was null.
- markdownlint passed for the sample README and this ticket.
- The code review found one inaccurate README sentence about missing settings,
  which was fixed. Its remaining notes were minor and needed no change.

Checks not run, because they need a real namespace and two app registrations:

- Provisioning the `sample-invoices` queue with the administration identity.
- Existence health checks with the administration identity.
- Deletion on shutdown with the administration identity.
- Sending and consuming with a runtime identity that has only Data Sender and
  Data Receiver.
