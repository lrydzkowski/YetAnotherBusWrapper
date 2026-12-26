# 08: Move the validation, registration, and client tests to the new API

**What to build:** The tests for validation, registration rules, and clients
check the rules of the new API. See "Testing Decisions" in
`.scratch/registration-api/spec.md`.

**Blocked by:** 03 (Register a namespace once and use it for its entities)

**Status:** done

- [x] `OptionsValidation`, `RegistrationRules`, `ClientSharing`,
  `TransportType`, and `ServiceRegistration` use the new API, except for the
  cases named in the next item.
- [x] Cases for behavior that only the old API has stay unchanged until ticket
  09: conflicting options on a shared client, and finding a consumer's entity by
  message type or name. List them under `## Comments` in this file, so that
  ticket 09 can delete them.
- [x] Every other rule tested today is still tested through the new API.
  Authentication, retry, and transport rules are tested on the namespace.
- [x] The credential transport type tests no longer call the client provider or
  build internal connection types. If the behavior can't be observed at host
  level, report the gap.
- [x] Tests of internal connection types are replaced by host-level cases where
  they cover behavior that stays. The rest are listed for ticket 09.
- [x] Changed snapshots differ only because of the new API or a message that now
  names the namespace.

## Comments

- Cases to delete in ticket 09, with their snapshots. They test behavior that
  only the old API has, and this ticket didn't change them:
  - Conflicting options on a shared client: `ClientSharing` T03 to T06 and T08
    to T11. They are the only cases left in `ClientSharingTests`, so the class,
    `IClientSharingTestCase`, and `Data/TestCases` go with them.
  - Finding a consumer's entity by message type or name: `RegistrationRules` T05
    to T08, T14 to T19, and T26, and `ServiceRegistration` T06.
  - Entities with their own connection: `OptionsValidation` T47. `Namespaces`
    T06, which ticket 07 mentions, belongs to the same group.
- Internal tests to delete in ticket 09:
  - `EntityConnectionResolverTests` resolves `QueueOptions` without a complete
    connection. Validation rejects these settings before a host can use them, as
    `OptionsValidation` T01, T12, and T14 show.
  - `ServiceBusConnectionTests` checks that connections are equal, which only
    client lookup by connection needs, and that `ToString` hides secrets. The
    library never writes a connection to a log or message, so `ToString` can't
    be observed at host level. If ticket 09 keeps the `ToString` override, decide
    there whether to keep its two tests.
- `OptionsValidation` T45 is unchanged too, but must not be deleted. It has no
  default namespace, so ticket 09 changes its expected message.
- The seven other `ClientSharing` cases (T01, T02, T07, and T12 to T15) moved to
  `NamespaceClientSharingTests`, next to the unchanged old class. They keep
  their numbers. Cases with different options now use the default namespace and
  namespace `events`. `Namespaces` T01 and T03 already count connections, so
  no case was added for that. T16 is new: two namespaces with the same
  connection string but different transport and retry options.
- The success path of finding a consumer's entity by name has no test until
  ticket 09 removes it. `ServiceRegistration` T03 and `RegistrationRules` T25
  and T27 used it only to set up other rules, so they moved to the new API.
- `OptionsValidation` T35 now sets an invalid `DuplicateDetectionWindow` on the
  rejected topic. A topic without a connection is valid in the new API, so the
  case would otherwise pass even if the topic were validated. It was checked to
  fail in a copy of the library that validates rejected topics.
- Several `OptionsValidation` cases have new names, because the setting they
  test is now on the namespace. T05 and T07 have invalid values on both the
  namespace and the entity, so they now fail with an `AggregateException` that
  contains both groups of errors.
- These pairs now register the same thing, because they differed only in the old
  and new API: `OptionsValidation` T10 and T32, T28 and T34, and
  `RegistrationRules` T09 and T31, T11 and T29. None was deleted. One of each
  pair can be removed later.
- There is no gap for the credential transport type. The tests send through a
  host to a host name that doesn't exist. Over WebSockets the send fails with
  `WebSocketException`, and over TCP with `ServiceBusException`. Both tests were
  checked to fail when the namespace uses `AmqpTcp`.
- 33 snapshots changed. The expected text was written before the test run, so
  any other difference would have failed a test:
  - The startup log names the namespace instead of "its own connection
    settings": `OptionsValidation` 002, 004, 011, 018, 024, 028, 029, 034, and
    035, `ServiceRegistration` 001 and 003, and the seven moved `ClientSharing`
    snapshots.
  - The error names the default namespace instead of the entity:
    `OptionsValidation` 001, 012 to 017, 020 to 022, 025, 026, and 030.
  - The errors are split between namespace and entity: `OptionsValidation` 005
    and 007.
- Code review ran on standards and spec. It led to the T35 change, T16, and new
  names for `RegistrationRules` T25 and T27. The result records that both client
  sharing classes use moved to `NamespaceClientSharingTests.cs`, so ticket 09
  can delete `ClientSharingTests.cs`. The mechanics repeated in both classes
  were left alone, because ticket 09 removes the old copy.
- The Release build has no warnings, and all 347 tests passed (346 before, plus
  T16). No library code changed.
- Changes are left uncommitted, as requested for this run.
