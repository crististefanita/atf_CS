# Local test change register

## At a glance

This register identifies the project-owned checks. The [shared library register](https://github.com/crististefanita/atf_j0/blob/main/docs/governance/ATF_Test_Changes_Baseline.md) records controls held by the producer.

## Local checks

- [C# project and documentation governance](../../atf-governance/src/test/ProjectGovernanceTests.cs). Keep NUnit rules, .NET project inventories, and evidence admission with the C# owners. The Java bridge retains its published contract.
- [Documentation contract](../../atf-governance/src/test/DocumentationLayoutTests.cs). The checks retain refusal and repair evidence.

The [declared paths](../../config/test-change-paths.txt) cover test sources, runner and build declarations, Shop fixtures and both Java bridges. The profile omits Git-ignored build outputs in the declared output directories. Tracked inputs there remain under review.

## Evidence for a change

| State | Owner action | Required evidence |
|---|---|---|
| `DRAFT` | Preserve the original base, paths and native selection | Obtain the original refusal and repair evidence |
| `ACTIVE` | Select the full Git base, expiry, reason, native filter and exact changed paths | An explicit deletion decision for each control with removals |
| `VERIFIED` | Move the reviewed record to this register with the receipt digest | Passing and rejected original TRX results bound to the reviewed source |
| Expired | Preserve history and open a fresh control for new work | A new base, selection and evidence |

The owning module reviews the precise delta. The governance reviewer checks the
independent refusal, the repaired case and the receipt before promotion. This is
the local control for native NUnit evidence.

## Record and verify native proof

- Before compiling, check the literal base and exact changed paths. Confirm
  the gate selection for the refusal and the declared selection for the pass.
- Build the verified Java bridge and NUnit projects with the locked build.
- Supply the exact base SHA and keep the receipt archive and native TRX files outside the checkout.
- Set `$control` to the active ID and `$scope` to a new external file. Use the same prepared stamp for both native runs.
- Temporarily withdraw the active approval for the rejected run. Run the same filter into a separate directory, then restore the approval before recording.
- Use the original TRX paths for `$acceptedReport` and `$rejectedReport`. Clear the temporary environment variables after the review.

<details>
<summary>Exact Git review and native proof commands</summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base -
$env:ATF_TEST_CHANGE_RUN_STAMP = dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes prepare $base - $control $scope
$env:ATF_TEST_CHANGE_BASE_REF = $base
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate --results-directory $acceptedDirectory --logger 'trx;LogFileName=governance.trx'
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes record $base $archive $control $scope $acceptedReport $rejectedReport
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base $archive
```

</details>

The ordinary component run checks the local integration. Supplying
`ATF_TEST_CHANGE_BASE_REF` explicitly enables Git review in the native test.
An existing archive can be supplied through `ATF_TEST_CHANGE_EVIDENCE_DIRECTORY`.

[Active feedback](../feedback/README.md) · [Shared library governance](https://github.com/crististefanita/atf_j0/blob/main/docs/governance/ATF_Governance_Library.md).

## Verified controls

The archived refusal and repaired pass cover each exact Git scope.

| Control | Tested Git commit | Receipt |
|---|---|---|
| F-038-EN | [7b6af72559c7](https://github.com/crististefanita/atf_CS/tree/7b6af72559c75d256c52557cb72f9c11668aa8c9) | `1696510c53dc` |
| F-038-RO | [c9b00a006d25](https://github.com/crististefanita/atf_CS/tree/c9b00a006d25d95df2568c2a2b479704f2befdf9) | `53ed25ee2476` |

- Open `receipts/<evidenceSha256>/receipt.properties` in the external archive using the full digest below.
- The manifest identifies `scope.properties` and the original `rejected-*.trx` and `passing-*.trx` reports.

<details>
<summary><strong>TRX refusal and repair receipts</strong></summary>

```yaml
testChanges:
  - id: F-038-EN
    status: VERIFIED
    evidenceSha256: 1696510c53dc14e4d685193cd01b90542b3061b5b2cfbd8cfb8ecaf2d349eace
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
    status: VERIFIED
    evidenceSha256: 53ed25ee2476ff29a2c35bf082131574bb290460eb3e951b3014a5465d7c9498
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

</details>

F-037 retained one original NUnit refusal and its repaired pass for each Git base. The receipt digest resolves the two original reports and the exact source scope.

<details>
<summary>Verified controls — NUnit and exact scope</summary>

```yaml
testChanges:
  - id: CS-F-037-G12-EN
    status: VERIFIED
    evidenceSha256: f7709222bf35f3b67b16187c2cba958176a30e2d506a17bce6705c20a95027a8
    base: 77d719a6c67333e93dee53618318b18a5f3a8eb5
    expires: 2027-01-03
    reason: Bind the local NUnit acceptance to the published exact-base test-change gate and preserve genuine refusal and repair evidence.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    allowDelete: false
    paths:
      - atf-governance/bridge/pom.xml
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/GovernancePublication.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/TestChangeAudit.java
      - atf-governance/src/main/Program.cs
      - atf-governance/src/main/SharedGovernanceBridge.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/TestChangeReview.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - build.ps1
      - config/test-change-paths.txt
      - lib/governance-provenance.json
      - test.ps1
  - id: CS-F-037-G12-RO
    status: VERIFIED
    evidenceSha256: 1b75f2ac57b6bd59bedb1798aa0947a5227df273f8b6ea78235cbdb58b249f61
    base: 91f6ee60585adee0f39bc7c1dd2c46f005546484
    expires: 2027-01-03
    reason: Bind the local NUnit acceptance to the published exact-base test-change gate and preserve genuine refusal and repair evidence.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    allowDelete: false
    paths:
      - atf-governance/bridge/pom.xml
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/GovernancePublication.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/TestChangeAudit.java
      - atf-governance/src/main/Program.cs
      - atf-governance/src/main/SharedGovernanceBridge.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/TestChangeReview.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - build.ps1
      - config/test-change-paths.txt
      - lib/governance-provenance.json
      - test.ps1
```

</details>
