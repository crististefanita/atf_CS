# Active feedback

## At a glance

Track pending work with an owner and an observable closure criterion. Stable rules belong in [governance](../Governance.md).

| ID | Priority | Owner | ToDo and closure criterion |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Retain measured acquisition, preparation, release and report shutdown durations per run and verify expected phase coverage |
| F-034 | P2 | [Reporting](../../atf-reporting/README.md) | Qualify all six existing cases on both engines. Retain the runner-verified TRX, audit and Extent, then compare both selections. Reject a foreign TRX and contradictory product names |
| F-039 | P2 | [Governance](../Governance.md) | Retain native refusal and repair evidence for the matrix routes and NUnit selections. [Review scope](Testing_Selection_Review.md) |
| F-040 | P2 | [Governance](../Governance.md) | Retain the native refusal and repair for the shared RAG selector profile. [Review scope](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Retain the protected-change refusal and repair receipts for the pilot test lane. Link the native parity and replay evidence. [Review scope](Testing_Selection_Review.md#langgraph-pilot-scope) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Add a path-specific diagnostic for malformed UTF-8. A mixed-corpus check must preserve valid citations and reject malformed sources selected explicitly |

<details>
<summary><strong>UI catalog governance review</strong></summary>

```yaml
testChanges:
  - id: UI-DOC-EN
    status: ACTIVE
    base: 83b5d1dbcb0c48c41f56b59978cb74943782df84
    expires: 2027-01-03
    reason: "Check that the UI catalog reflects the public methods on UiActions."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
```

</details>
