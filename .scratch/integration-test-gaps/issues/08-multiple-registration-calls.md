# 08: Test calling AddYetAnotherBusWrapper more than once

**What to build:** A new `Features/ServiceRegistration/` feature that calls
`AddYetAnotherBusWrapper` twice and checks the shared registry and the
hosted service registration. See "Gap 9" in
`.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] New `ServiceRegistrationTests` with interface, generator and runner
  that takes two configure actions.
- [x] `T01RegistrationsSplitAcrossCalls` expects one hosted service, all
  entities provisioned and both messages delivered.
- [x] `T02DisableHostedServicesInSecondCall` expects no hosted service,
  nothing provisioned and a send that still works.
- [x] `T03SameMessageTypeInBothCalls` expects the "already registered"
  `InvalidOperationException`.
