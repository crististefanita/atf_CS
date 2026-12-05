# Native selection and early admission


<details>
<summary><strong>Native selection and early admission</strong></summary>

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
