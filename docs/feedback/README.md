# Active feedback

## At a glance

Track pending work with an owner and an observable closure criterion. Stable rules belong in [governance](../governance/Governance.md).

| ID | Priority | Owner | ToDo and closure criterion |
|---|---|---|---|
| F-039 | P2 | [Governance](../governance/Governance.md) | Retain native refusal and repair evidence for the matrix routes and NUnit selections. [Review scope](Testing_Selection_Review.md) |
| F-040 | P2 | [Governance](../governance/Governance.md) | Retain the native refusal and repair for the shared RAG selector profile. [Review scope](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Cite only committed Git sources and bind the native reader to the same commit as the pilot. [Acceptance](#rag-source-admission) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Add a path-specific diagnostic for malformed UTF-8. A mixed-corpus check must preserve valid citations and reject malformed sources selected explicitly |

<a id="shop-order-id-type"></a>

F-045 closed. NUnit accepts a nonblank JSON string order ID and rejects numeric and Boolean IDs. [Shared fixture](../../atf-shop-contracts/src/test/shop-acceptance.json)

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

F-046 closed. The mixed probe rejects a missing API row, changed comparison and substituted screenshot. [NUnit probe](../../atf-reporting/src/test/ReportAdapterTests.cs)

## CS-SHOP-COMPONENTS-EN

```yaml
testChanges:
  - id: CS-SHOP-COMPONENTS-EN
    status: ACTIVE
    base: 96d8fb1a0e18d6bdf0d501d7c50e33c9b8354cd1
    expires: 2027-01-08
    reason: Apply the requested Shop change and verify its exact protected paths with the native selection.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-reporting/bridge/src/main/java/com/atf/reporting/bridge/ReportRun.java
      - atf-reporting/bridge/src/main/java/com/atf/reporting/ReportEvidenceReview.java
      - atf-reporting/src/test/ReportAdapterTests.cs
      - atf-shop/src/main/Flows/CatalogStage.cs
      - atf-shop/src/main/Pages/ProductPage.cs
      - atf-shop/src/test/Fixtures/ShopFlowFixture.cs
      - atf-shop/src/test/ProductNameTests.cs
```
