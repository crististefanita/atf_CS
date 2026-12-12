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

<details>
<summary><strong>Controlul publicării Governance Kit</strong></summary>
```yaml
testChanges:
  - id: CS-GOVERNANCE-KIT-G19-EN
    status: ACTIVE
    base: 2599bc4f3d9d20564b6d9df4150f6ecf7b63d10a
    expires: 2027-01-03
    reason: Select the qualified producer pair and retain the local governance and binary admission.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/pom.xml
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/GovernancePublication.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/TestChangeAudit.java
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - lib/governance-provenance.json
  - id: CS-GOVERNANCE-KIT-G19-RO
    status: ACTIVE
    base: f34e589446dcdb9668f3da367f8d8501621c198c
    expires: 2027-01-03
    reason: Select the qualified producer pair and retain the local governance and binary admission.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/pom.xml
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/GovernancePublication.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/TestChangeAudit.java
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - lib/governance-provenance.json

```

</details>
