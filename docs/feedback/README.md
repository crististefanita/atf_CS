# Active feedback

## At a glance

Track pending work with an owner and an observable closure criterion. Stable rules belong in [governance](../governance/Governance.md).

| ID | Priority | Owner | ToDo and closure criterion |
|---|---|---|---|
| F-039 | P2 | [Governance](../governance/Governance.md) | Retain native refusal and repair evidence for the matrix routes and NUnit selections. [Review scope](Testing_Selection_Review.md) |
| F-040 | P2 | [Governance](../governance/Governance.md) | Retain the native refusal and repair for the shared RAG selector profile. [Review scope](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Cite only committed Git sources and bind the native reader to the same commit as the pilot. [Acceptance](#rag-source-admission) |
| <a id="shop-order-id-type"></a>F-045 | P2 | [Shop contracts](../../atf-shop-contracts/README.md) | Accept a nonblank text order ID and reject a boolean in NUnit. [Rule](../../atf-shop-contracts/src/main/ShopApiRules.cs#L62) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Add a path-specific diagnostic for malformed UTF-8. A mixed-corpus check must preserve valid citations and reject malformed sources selected explicitly |

F-032 closed. Reconcile the measured browser phases and report open and close with the native [NUnit component checks](../../atf-nunit/src/test/LifecycleTests.cs).

<a id="rag-source-admission"></a>

## F-041 · Git source admission

The native reader can cite an ignored Markdown file under `docs/` while the pilot's Git status command reports a clean checkout. Use the reviewed commit as the source inventory and read its regular Git blobs.

| Check | Acceptance |
| --- | --- |
| Native retrieval | Keep an eligible committed document. Exclude an ignored file, an untracked file, a staged addition and a Git link. |
| Explicit source selection | Reject paths absent from the reviewed commit and name the rejected path in the diagnostic. |
| Replay | Bind citations to bytes from the same commit used by the pilot. A local edit cannot alter excerpts. Advancing the commit requires a new capture. |

Keep the existing pilot evidence inventory and retained verdict. Apply F-036 to UTF-8 decoding of admitted blobs.

[Native reader](../../atf-rag/src/main/SourceRetrieval.cs) · [Pilot](../../atf-rag/pilot/pilot.mjs) · [Source checks](../../atf-rag/src/test/SourceRetrievalTests.cs)

## F-034 · Full Shop evidence

Closed after both engines passed the six NUnit scenarios with the same ordered business evidence. [Qualification manifest](../../artifacts/reports/shop-pliers-20261209/manifest.json)

The admission tests reject foreign TRX files and conflicting product names. [Native admission tests](../../atf-governance/src/test/NativeRunEvidenceTests.cs)

<details>
<summary><strong>Technical control for Reporting adoption</strong></summary>

```yaml
testChanges:
  - id: CS-REPORTING-J35-EN
    status: ACTIVE
    base: 09cd5e810a5be7d7059c2dfdd6743537b4ba0ffa
    expires: 2027-01-16
    reason: Select the original producer-qualified Reporting pair and verify the loaded bridge coordinate and exact artifact bytes.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    paths:
      - lib/library-provenance.json
      - atf-reporting/bridge/pom.xml
      - atf-reporting/bridge/src/main/java/com/atf/reporting/bridge/Bridge.java
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-reporting/src/test/ReportAdapterTests.cs
  - id: CS-REPORTING-J35-RO
    status: ACTIVE
    base: fcbd648fdcafbf9151592f704e6ed6edb81a017f
    expires: 2027-01-16
    reason: Select the original producer-qualified Reporting pair and verify the loaded bridge coordinate and exact artifact bytes.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    paths:
      - lib/library-provenance.json
      - atf-reporting/bridge/pom.xml
      - atf-reporting/bridge/src/main/java/com/atf/reporting/bridge/Bridge.java
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-reporting/src/test/ReportAdapterTests.cs
```

</details>

<details>
<summary><strong>Shop contract parity approval</strong></summary>

```yaml
testChanges:
  - id: CS-SHOP-PARITY-EN
    status: ACTIVE
    base: b5dc9102c95d5b5811fde2e376a4cbe1219f6c8b
    expires: 2027-01-08
    reason: Apply the approved Shop contract repair and run the existing native gate for its exact protected paths.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop-contracts/src/main/ShopApiRules.cs
      - atf-shop-contracts/src/test/shop-acceptance.json
      - atf-shop/src/main/Configuration/ShopSettings.cs
```

</details>
