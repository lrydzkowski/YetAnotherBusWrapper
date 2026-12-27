# 03: Test health checks without bus registration and with instance suffix

**What to build:** HealthChecks test cases for the missing
`AddYetAnotherBusWrapper` error and for entity names with an instance
suffix. See "Gap 8" in `.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `IHealthChecksTestCase` has `bool RegistersBus => true` and a default
  `ConfigureBus(YetAnotherBusWrapperBuilder builder)`.
- [x] `T08HealthChecksWithoutBusRegistration` expects the
  `InvalidOperationException` saying health checks require
  `AddYetAnotherBusWrapper`.
- [x] `T09InstanceSuffix` expects `Unhealthy` entries whose descriptions show
  the suffixed entity names.
- [x] Existing HealthChecks snapshots are unchanged.
