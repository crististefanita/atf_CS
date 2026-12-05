# Selecție nativă și admitere timpurie


<details>
<summary><strong>Selecție nativă și admitere timpurie</strong></summary>

```yaml
testChanges:
  - id: F-039-EN
    status: ACTIVE
    base: 3f994175b6db8cccbca5030180c6aab8ca761d0d
    expires: 2027-01-03
    reason: Bind matrix navigation to the test script and existing NUnit category selections.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes'
    paths:
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
  - id: F-039-RO
    status: ACTIVE
    base: 6e87a3d18ab6db6e8276ebcb5e6a2cd896e50891
    expires: 2027-01-03
    reason: Bind matrix navigation to the test script and existing NUnit category selections.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes'
    paths:
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
```

</details>

<a id="rag-selection-scope"></a>

<details>
<summary><strong>Domeniul selecțiilor RAG</strong></summary>

```yaml
testChanges:
  - id: F-040-EN
    status: ACTIVE
    base: f9225e93d728813e583413280378bd4176c49fdb
    expires: 2027-01-03
    reason: Bind the local RAG selection table to the shared Markdown rule and exact test sources.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
  - id: F-040-RO
    status: ACTIVE
    base: 8d795d770505eafd7df1eaa5ab6ba819bbd94fa3
    expires: 2027-01-03
    reason: Bind the local RAG selection table to the shared Markdown rule and exact test sources.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
```

</details>

<a id="langgraph-pilot-scope"></a>

<details>
<summary><strong>Domeniul pilotului LangGraph</strong></summary>

```yaml
testChanges:
  - id: F-041-EN
    status: ACTIVE
    base: 5bf18463c4ba62fa76d6cfc6b6819b13c920dcb8
    expires: 2027-01-03
    reason: Bind the local LangGraph pilot, dependency lock, native adapter and replay tests to the protected scope.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - config/test-change-paths.txt
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-rag/pilot/native-review.mjs
      - atf-rag/pilot/package-lock.json
      - atf-rag/pilot/package.json
      - atf-rag/pilot/pilot.mjs
      - atf-rag/pilot/pilot.test.mjs
      - atf-rag/pilot/review-inputs.mjs
  - id: F-041-RO
    status: ACTIVE
    base: 3170ac1d7b25451b9c25e090a3fc200148310f3c
    expires: 2027-01-03
    reason: Bind the local LangGraph pilot, dependency lock, native adapter and replay tests to the protected scope.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - config/test-change-paths.txt
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-rag/pilot/native-review.mjs
      - atf-rag/pilot/package-lock.json
      - atf-rag/pilot/package.json
      - atf-rag/pilot/pilot.mjs
      - atf-rag/pilot/pilot.test.mjs
      - atf-rag/pilot/review-inputs.mjs
```

</details>
