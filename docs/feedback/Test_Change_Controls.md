# Control activ pentru edițiile documentației

[Registrul modificărilor](../governance/ATF_Test_Changes_Baseline.md).

```yaml
testChanges:
  - id: F-038-EN
    status: ACTIVE
    base: acd1859a32c3fd228f33b0d423413752fda9a645
    expires: 2027-01-03
    reason: Delegate paired Markdown to the pinned shared library and retain the supported NUnit adapter check.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/src/main/DocumentationRules.cs
      - atf-governance/src/main/EditionAudit.cs
      - atf-governance/src/main/MarkdownContent.cs
      - atf-governance/src/main/ReadmeRules.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/GovernanceRulesTests.cs
  - id: F-038-RO
    status: ACTIVE
    base: 079d0088e40546121a39e46c5c8d0b5c91259c8b
    expires: 2027-01-03
    reason: Delegate paired Markdown to the pinned shared library and retain the supported NUnit adapter check.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/src/main/DocumentationRules.cs
      - atf-governance/src/main/EditionAudit.cs
      - atf-governance/src/main/MarkdownContent.cs
      - atf-governance/src/main/ReadmeRules.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/GovernanceRulesTests.cs
```
