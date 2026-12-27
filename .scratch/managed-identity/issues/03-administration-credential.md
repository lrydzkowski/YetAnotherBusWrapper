# 03: Separate administration credential

**What to build:** A platform engineer can give provisioning and existence
health checks a different identity from the runtime one. The engineer sets
`AdministrationCredential` on a credential-based queue or topic, so the
runtime identity only needs Data Sender and Data Receiver while the
administration identity has Data Owner.

The administration client is resolved in this order:

1. `AdministrationConnectionString`
2. `FullyQualifiedNamespace` with `AdministrationCredential`
3. The entity's main settings

Administration clients are shared by the same connection identity, and the
retry consistency check applies to them. See the spec in
`.scratch/managed-identity/spec.md`.

**Blocked by:** 02 (Connect queues and topics with a namespace and token
credential)

**Status:** done

- [x] `QueueOptions` and `TopicOptions` have `AdministrationCredential`.
- [x] Validation fails when `AdministrationCredential` is set without
  `FullyQualifiedNamespace`.
- [x] Validation fails when both `AdministrationConnectionString` and
  `AdministrationCredential` are set.
- [x] Disabled entities skip these rules.
- [x] Provisioning, deletion on shutdown, and existence health checks use the
  administration client resolved in the order above.
- [x] Administration clients with the same namespace and the same
  `AdministrationCredential` instance are shared, and the retry consistency
  check reports different retry options on them.
- [x] New `OptionsValidation` test cases cover both rules.
- [x] A new `ClientSharing` test case mirrors the existing shared administration
  connection string case, using a shared `AdministrationCredential` instance.
- [x] The README documents `AdministrationCredential`, the administration
  resolution order, and which role each identity needs.
- [x] Existing integration tests pass with unchanged snapshots.

## Comments

- `EntityConnectionResolver.ResolveAdministration` applies the order
  `AdministrationConnectionString`, then `FullyQualifiedNamespace` with
  `AdministrationCredential`, then the main connection. Provisioners, the
  health checker, and the retry consistency check already used
  `EntityConnections.Administration`, so they needed no change. Sharing
  comes from the existing `TokenCredentialConnection` equality (namespace
  plus credential instance).
- The two rules live in a new
  `OptionValueRules.GetAdministrationAuthenticationFailures`, called by both
  validators after the `Enabled` skip. Messages: "X 'name' requires
  FullyQualifiedNamespace when AdministrationCredential is set." and "X
  'name' sets both AdministrationConnectionString and
  AdministrationCredential, but only one of them can be set."
- Decision: `ResolveAdministration` falls back to the main connection when
  `AdministrationCredential` is set without a namespace instead of
  throwing. Validation rejects that combination before any client is
  created, and the fallback matches step 3 of the resolution order.
- New `OptionsValidation` cases: 21 (administration credential without a
  namespace), 22 (both administration options), 23 (disabled topic with
  both administration options, starts), 24 (valid namespace, credential,
  and administration credential, starts). Case 24 is extra and matches the
  spec's "valid credential-based configuration" case.
- New `ClientSharing` case 8 mirrors case 5: queue and topic have separate
  main credentials and share one `AdministrationCredential` instance, with
  different retry options. Start fails with the administration client
  message ("same administration namespace and credential instance"). Like
  cases 6 and 7, it keeps the hosted service, sends nothing, and turns off
  `CreateOnStartup`, so nothing connects.
- README: options reference lists `AdministrationCredential`. The
  Authentication section has the resolution order, an example with two
  credentials, the two new validation rules, and which identity needs which
  role. Clients and lifecycle describes administration client sharing by
  `AdministrationCredential` instance. The example uses host-created
  credential variables instead of `ManagedIdentityId`, because that
  `Azure.Identity` API couldn't be checked against a local package.
- Not done (judgement calls from review): pass an options object instead of
  loose values through the resolver and validators, and add a glossary
  entry for "administration client".
- Checks: `dotnet build` succeeded with 0 warnings and 0 errors. The full
  `dotnet test` run passed 144/144 after the five new snapshots were
  accepted (the first run of the two affected classes failed only on those
  five missing snapshots). No existing snapshot changed. `markdownlint-cli2`
  reports 0 issues on README.md and this ticket. Code review (standards and
  spec) found no hard violations or missing requirements. Applied from
  review: README option bullets now mention deletion on shutdown, and the
  example says where its credential variables come from.
