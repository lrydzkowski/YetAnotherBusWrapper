# 05: Send invoices over an Entra ID connection

**What to build:** An application developer can send an invoice with
`POST /invoices` through a second connection. That connection authenticates
with `ClientSecretCredential` and uses `AmqpWebSockets`. All other entities
keep the connection string and `AmqpTcp`, so one application shows both ways to
connect.

The invoices queue is enabled by default. The README lists everything needed to
run the sample, and startup fails with a clear message when an Entra ID setting
is missing. A developer without an app registration can disable the queue with
one setting and run the other scenarios.

In this ticket, the runtime identity also handles administration. See the
"Invoices and the Entra ID connection" and "Documentation" sections and user
stories 1-17 and 40 in `.scratch/sample-api-new-features/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] `POST /invoices` sends `InvoiceIssued` to the `invoices` queue, and a
  consumer records it so that `GET /received` shows it.
- [x] The queue reads its settings from a separate `ServiceBusEntraId` section
  and doesn't bind the shared `ServiceBus` section.
- [x] The committed namespace, tenant ID, client ID, and client secret are
  empty. The transport type is `AmqpWebSockets`.
- [x] The queue is enabled by default, is created on startup, and has the entity
  name `sample-invoices`.
- [x] One `ClientSecretCredential` instance is shared through dependency
  injection and set on the options in code.
- [x] Startup fails when the tenant ID, client ID, or client secret is missing.
  The message names every missing setting and never contains a secret value.
- [x] When the invoices queue is disabled, the sample starts without Entra ID
  settings, creates no credential, and returns 409 from `POST /invoices`.
- [x] Only the sample project references `Azure.Identity`. The version is in
  central package management.
- [x] The README lists the prerequisites from the spec: the namespace and its
  tier, the connection string with Manage rights, the app registration, the
  namespace host name, the Data Owner role, and outbound ports 5671 and 443.
- [x] The README has a `dotnet user-secrets set` command for each required
  value and explains how to disable the invoices queue.
- [x] The README describes the invoices scenario, says that both connections can
  use the same namespace or different ones, and explains why the sample has two
  clients.
- [x] The HTTP request file has a request for an invoice.
- [x] With hosted services disabled, the running sample confirms these cases:
  it starts with placeholder values, it fails for each missing setting, and it
  returns 409 when the queue is disabled.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists Entra ID sign-in, provisioning, sending, and consuming
  over WebSockets in a real namespace as not run.

## Comments

- `Azure.Identity` 1.21.0 is in the local NuGet cache and has a `net10.0`
  build. The constructor of `ClientSecretCredential` rejects missing values, so
  create the credential only when the queue is enabled.

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The startup check also covers `FullyQualifiedNamespace`, so one error names
  every missing `ServiceBusEntraId` value. The library would otherwise report
  the namespace only after the other values were set.
- The credential is a lazy `TokenCredential` singleton. The queue options
  resolve it only when the queue is enabled, and this triggers the check. A
  disabled queue therefore needs no Entra ID settings.
- The request body has `customerId` and `total`. The server generates the
  invoice ID.
- The queue doesn't get `ServiceBus:ClientRetry`, because it doesn't bind that
  section. It uses the library's default retry options.
- `AdministrationClientId` and `AdministrationClientSecret` are left for
  ticket 06.
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker. A one-line cleanup in `EntraIdOptionsValidator.cs` followed. The test
  project doesn't reference the sample, so only the build and the sample checks
  were repeated after it.
- The sample ran with hosted services disabled and a placeholder connection
  string:
  - With placeholder Entra ID values it started, and `GET /received` returned
    an empty list.
  - With the namespace, tenant ID, client ID, or client secret missing, startup
    failed and named the setting. With all four missing, one error named them
    all. The placeholder secret never appeared in the output.
  - With the queue disabled and no Entra ID values it started, and
    `POST /invoices` returned 409.
- markdownlint passed for the sample README and this ticket.
- The code review found no missing requirements and one minor style issue, which
  was fixed. Its optional suggestions weren't applied: a constant for the
  `Invoices` section name, an error message that doesn't name the queue, and a
  keyed credential. Ticket 06 may need the last one.

Checks not run, because they need a real namespace and an app registration:

- Entra ID sign-in with `ClientSecretCredential`.
- Provisioning the `sample-invoices` queue.
- Sending and consuming invoices over WebSockets, including the invoice in
  `GET /received`.
