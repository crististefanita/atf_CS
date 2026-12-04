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
| `ACTIVE` | Select the full Git base, expiry, reason, native filter and exact changed paths | An explicit deletion decision for each control with removals |
| `VERIFIED` | Move the reviewed record to this register with the receipt digest | Passing and rejected original TRX results bound to the reviewed source |
| Expired | Preserve history and open a fresh control for new work | A new base, selection and evidence |

The owning module reviews the precise delta. The governance reviewer checks the
independent refusal, the repaired case and the receipt before promotion. This is
the .NET companion to Java F-079 and follows the J1 test-change register model.

## Record and verify native proof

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
