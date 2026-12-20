# 06: Test the default and generic instance name providers

**What to build:** EntityNames test cases for
`UseInstanceNameProvider<TProvider>()` and for `EnvironmentInstanceNameProvider`
with and without `WEBSITE_INSTANCE_ID`. See "Gap 3" in
`.scratch/integration-test-gaps/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `IEntityNamesTestCase` has an `InstanceNameProviderSource` default
  member returning `Instance`; the runner registers the provider by source.
- [x] `T09GenericProviderRegistration` uses a new `FixedInstanceNameProvider`.
- [x] `T10DefaultProviderWithWebsiteInstanceId` sets and restores
  `WEBSITE_INSTANCE_ID` and expects the suffix `website-instance-01`.
- [x] `T11DefaultProviderMachineName` scrubs the sanitized machine name to
  `{MachineName}` in the snapshot.
- [x] Existing EntityNames snapshots are unchanged.

## Comments

- `InstanceName` on the test case is the input for the chosen source. For
  `Instance` the substitute returns it. For `Generic` it is
  `FixedInstanceNameProvider.InstanceName` and only documents the expected
  suffix. For `Default` the runner sets `WEBSITE_INSTANCE_ID` to it and
  restores the old value in `finally`; an empty value clears the variable, so
  T11 falls back to the machine name.
- The `{MachineName}` scrubber replaces `-<sanitized machine name>` and runs
  only for `Default` cases, so a short machine name can't change other
  snapshots.
- No existing EntityNames snapshot changed.
