# 06: Move the README, sample, and load tests to the new API

**What to build:** Every example a user finds uses the new API, and a developer
who used the release candidate can upgrade from the README alone. See
"Documentation" and "Old and new API" in `.scratch/registration-api/spec.md`.

**Blocked by:** 01 (Add SendAsync overloads that take a cancellation token),
04 (Default entity names to the logical entity name), 05 (Set provisioning
defaults on the namespace)

**Status:** done

- [x] The sample registers its connection string namespace as the default and
  its Entra ID namespace by name. Its configuration files match, and all
  scenarios in the sample README are still covered.
- [x] The sample still starts when the Entra ID entities are disabled and their
  settings are empty.
- [x] The load test applications use one registered namespace, with a connection
  string or a managed identity as today. Their infrastructure settings still
  match the option names.
- [x] Neither uses an old registration method or an entity-level connection,
  retry, or transport option.
- [x] The README describes only the new API, including namespaces, one client
  per namespace, default names, the startup log, and provisioning defaults.
- [x] README examples show a send-only entity without a callback. That form
  compiles as an old method until ticket 09, so the examples are checked again
  there.
- [x] The README has an upgrade section with the old and new API calls, and the
  two changes the compiler can't catch: connection settings left on an entity
  are ignored, and a missing entity name no longer fails startup.
- [x] The solution builds and markdownlint passes on the changed files. Report
  whether the sample was run against a real namespace.

## Comments

- The sample was not run against a real namespace, and Entra ID sign-in was not
  tested. The sample and the three load test applications were run against the
  Service Bus emulator with a connection string and the `invoices` queue
  disabled.
- In the emulator run, every sample scenario endpoint got one basic request.
  Enabled entities sent and consumed their messages, and `audit` and `invoices`
  returned 409. The load test sender delivered to the queue and the topic with
  status 202, and all three load test applications reported healthy. The message
  counts of the consumer applications were not read.
- The emulator rejects two sample settings that this ticket didn't change: the
  7-day time to live of `orders` and the 10-minute duplicate detection window of
  `prices`. For the run, the `orders` queue was created beforehand and the window
  was set to 5 minutes through an environment variable.
- With the Entra ID settings empty, the sample starts when `invoices` is disabled
  and fails with one error that names the missing settings when it is enabled.
  The library runs namespace `Configure` callbacks even for an unused namespace,
  so the sample checks `ServiceBusEntraId:Invoices:Enabled` before it creates a
  credential.
- The sample namespaces set `CreateOnStartup`. The disabled `audit` queue sets it
  to `false`, because it didn't have the option before. Entity names in Service
  Bus are unchanged. Three subscriptions now use their default names.
- The load tests bind the `ServiceBus` section only to the namespace. Entity
  options set there, such as `ServiceBus__MaxConcurrentCalls` for the topic
  consumer, no longer apply. No file in the repository sets them. The Bicep
  setting `ServiceBus__FullyQualifiedNamespace` still matches.
- The load test sender registers its queue and topic without a callback. Like the
  README examples, these calls compile as the old methods until ticket 09.
- The README describes the final API. Until ticket 09, connection settings left
  on an entity still apply, and a missing default namespace still gives the old
  error. Don't release this README before ticket 09.
- All README registration examples were compiled in a temporary project, except
  the old-API example in the upgrade section. Four short snippets that send or
  consume messages were not compiled.
- Code review ran on standards and spec. It led to a guard clause in the sample,
  a clearer queue name in a README example, a fix in the upgrade table, and one
  wording fix. After it, the solution and the examples were built again.
- The Release build has no warnings, all 346 tests passed, and markdownlint
  passes on the changed files.
- Changes are left uncommitted, as requested for this run.
