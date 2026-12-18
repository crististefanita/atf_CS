# Test-change register

## At a glance

Local tests and controls belong to C#. J0 maintains the shared rules and libraries. The register ties protected changes to the reviewed scope and native result.

## What needs review

- Test sources and fixtures. Review assertions, selection, coverage and the expectations they encode.
- Build and runner settings. Review effects on execution, reporting and the evidence retained.
- For moves, declare both paths and approve removal of the original.

The [protected path profile](../../config/test-change-paths.txt) defines the local scope. It covers test sources, build settings, Shop fixtures and both Java bridges.

<a id="test-change-review"></a>

## From change to evidence

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    accTitle: Test-change review path
    accDescr: Scope leads to approval, native evidence and the register.
    Scope["Scope"] -->|submit| Owner["Approval"]
    Owner -->|approve| Proof["Evidence"]
    Proof -->|verify| Record["Register"]
```

<details>
<summary><strong>Legend — roles and evidence</strong></summary>

- **Scope.** Resolve the full Git base and exact protected paths. A `DRAFT` captures the proposal.
- **Approval.** The module owner explains the change and approves the `ACTIVE` declaration in [feedback](../feedback/README.md). Check its expiry and native selection.
- **Evidence.** In an isolated worktree, use the same tested source for the expected refusal and repaired pass. Keep the original `TEST-CHANGE-REQUIRED` result with its path and base.
- **Record.** The governance reviewer checks the native results and the receipt before marking the record `VERIFIED`.

</details>

<details>
<summary><strong>References — policy and native entry point</strong></summary>

- [Project policy](Governance.md)
- [Native review entry point](../../atf-governance/src/test/ProjectGovernanceTests.cs)
- [Shared library register](https://github.com/crististefanita/atf_j0/blob/main/docs/governance/ATF_Test_Changes_Baseline.md)

</details>

## Run the review

Before building, compare the declared paths with the protected diff and confirm the native selection for each run. Retain the original results outside the worktree.

<details>
<summary><strong>Native commands and evidence capture</strong></summary>

- Build the pinned bridge and NUnit projects with `./build.ps1 -Locked`. Set the base, archive, control ID, scope file and output directory for the reviewed change.
- Temporarily withdraw approval and run the same NUnit filter to a separate directory for the refusal. Restore approval for the passing run and keep the same scope stamp.
- Point `$acceptedReport` and `$rejectedReport` to the original TRX files. Clear the review variables when finished.

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base -
$env:ATF_TEST_CHANGE_RUN_STAMP = dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes prepare $base - $control $scope
$env:ATF_TEST_CHANGE_BASE_REF = $base
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate --results-directory $acceptedDirectory --logger 'trx;LogFileName=governance.trx'
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes record $base $archive $control $scope $acceptedReport $rejectedReport
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base $archive
```

</details>

## Verified controls

Each entry records a past review. A new review uses its own Git base and approval, with fresh evidence for the changed scope.

<details>
<summary><strong>Find the original reports</strong></summary>

- Find the control by ID and open `receipts/<evidenceSha256>/receipt.properties` in the external archive.
- `scope.properties` identifies the Git scope and tested source.
- Compare the original `rejected-*.trx` and `passing-*.trx` reports listed in the manifest.

</details>

<details>
<summary><strong>Markdown review and NUnit integration</strong></summary>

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

<details>
<summary><strong>Initial adoption of the shared gate</strong></summary>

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

<details>
<summary><strong>Native run and original Extent evidence</strong></summary>

```yaml
testChanges:
  - id: F-034-EN-RUN
    status: VERIFIED
    evidenceSha256: bbafb4db3b03adbc1c1647d5d0ac98ece3d64c2dbfb62975d5ad7ef94a58e1ac
    base: 7741f2926bfb3d70b02010b63807057dd3f37e96
    expires: 2027-01-03
    reason: Require normal NUnit application selection to admit the matching original Extent run and its authored audit.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/NativeRunEvidence.cs
      - atf-governance/src/main/Program.cs
      - atf-governance/src/test/NativeRunEvidenceTests.cs
      - test.ps1
  - id: F-034-RO-RUN
    status: VERIFIED
    evidenceSha256: 081d243fe2fc96043381edfdeed596133a5d1418b07ebec9c33b63b573d9883c
    base: d958287c154aac22c725c118dfabb0b7a12dcdf1
    expires: 2027-01-03
    reason: Require normal NUnit application selection to admit the matching original Extent run and its authored audit.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/NativeRunEvidence.cs
      - atf-governance/src/main/Program.cs
      - atf-governance/src/test/NativeRunEvidenceTests.cs
      - test.ps1
```

</details>

<details>
<summary><strong>UI catalog governance</strong></summary>

```yaml
testChanges:
  - id: UI-DOC-EN
    status: VERIFIED
    evidenceSha256: 6621dbf82502400b7c68ee596d0750aa3e58420c28323d576402b1e9e488ee21
    base: 83b5d1dbcb0c48c41f56b59978cb74943782df84
    expires: 2027-01-03
    reason: "Check that the UI catalog reflects the public methods on UiActions."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
  - id: UI-DOC-RO
    status: VERIFIED
    evidenceSha256: 499ea4a5154fed614544871809d017b2c9b550404997047cbebe08691ce93523
    base: dfb881fee8e8cf5c941645971d421e9b6ce0e519
    expires: 2027-01-03
    reason: "Verifică dacă documentația UI reflectă metodele publice din UiActions."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
```

</details>

<a id="langgraph-pilot-evidence"></a>

<details>
<summary><strong>LangGraph pilot and native approval</strong></summary>

- The [RAG guide](RAG.md) shows how to run the optional pilot.
- The native receipts bind each approved change to the original refusal and repair on its exact Git base.
- Open the pilot manifest at `pilot/7c19fc6bab6dced1289d24a5c9cd03cb704e16d9af11b1b646cc673b818055f2/manifest.json` in the same external archive. It binds the native receipts to the restarted runs and their file hashes.
- The replay evidence covers a native pass, a native refusal and refusal of changed evidence before verification.

```yaml
testChanges:
  - id: F-041-EN
    status: VERIFIED
    evidenceSha256: 27b5491a1ff16b91d6f0a8b2291864931b09d273084d4460f151ed4a7492a476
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
    status: VERIFIED
    evidenceSha256: 7df7818fd14490d6b91c97cd63f67cd8a793fb285c54e7474bdbe88b4ca9ea51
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

<details>
<summary><strong>UI example compilation</strong></summary>

```yaml
testChanges:
  - id: UI-API-EN
    status: VERIFIED
    evidenceSha256: 2217b6f916587370594bf935b1695e270b5ec0f8434d58c8494804dc2ef8c021
    base: 276a5cead6c8d0b686e07b741fe065a75edeec3f
    expires: 2027-01-03
    reason: "Compile the documented examples against the current UI API and reject invalid calls."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.UiCatalogExamplesTests.DocumentedExamplesCompileAgainstTheLiveNeutralUi|FullyQualifiedName=Atf.Governance.Checks.UiCatalogExamplesTests.BothProvidersRouteReadersToTheSharedExamples"'
    paths:
      - atf-governance/src/test/Atf.Governance.Checks.csproj
      - atf-governance/src/test/UiCatalogExamplesTests.cs
      - atf-governance/src/test/packages.lock.json
      - test.ps1
  - id: UI-API-RO
    status: VERIFIED
    evidenceSha256: 35497810d943b88dcbe4f5e5b39160acaf70ed9e6793e4d6d5bf0f1c82316a69
    base: cbbcd408590cd7a3ee46a5c6090f89e1d68ceae7
    expires: 2027-01-03
    reason: "Compilează exemplele documentate cu API-ul UI curent și respinge apelurile invalide."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.UiCatalogExamplesTests.DocumentedExamplesCompileAgainstTheLiveNeutralUi|FullyQualifiedName=Atf.Governance.Checks.UiCatalogExamplesTests.BothProvidersRouteReadersToTheSharedExamples"'
    paths:
      - atf-governance/src/test/Atf.Governance.Checks.csproj
      - atf-governance/src/test/UiCatalogExamplesTests.cs
      - atf-governance/src/test/packages.lock.json
      - test.ps1
```

</details>

<details>
<summary><strong>Compact prose governance</strong></summary>

```yaml
testChanges:
  - id: DOC-READ-EN
    status: VERIFIED
    evidenceSha256: 7f2e2efda3e9a5dbd2d323951962ed6d09f2f3e93133738028ef9410caca3ba0
    base: 9e9a74d592f1e6d687bf9f6bf92f7ca9798df3a4
    expires: 2027-01-03
    reason: "Bound visible prose and explain how to repair a dense paragraph."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.DocumentationLayoutTests.WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/src/test/DocumentationLayoutTests.cs
  - id: DOC-READ-RO
    status: VERIFIED
    evidenceSha256: 98d49f6b19eba198bf751938d692ed42cc2b06bb73c32f18da8e3771b6a32a6d
    base: 1c04a812421fd3a245079346297361fb09258432
    expires: 2027-01-03
    reason: "Limitează proza vizibilă și explică remedierea potrivită pentru fiecare paragraf dens."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.DocumentationLayoutTests.WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/src/test/DocumentationLayoutTests.cs
```

</details>

<details>
<summary><strong>Compact prose governance</strong></summary>

```yaml
testChanges:
  - id: DOC-DIAGRAM-EN
    status: VERIFIED
    evidenceSha256: e37944d344412ec6717406bb0837afe99a49337f5b749927802791d785577aeb
    base: 4e64ac91fc4395e0ed59552d6baf0e60f187d2c8
    expires: 2027-01-03
    reason: "Keep the opening diagram focused on one question and explain how to repair it."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.DocumentationLayoutTests.WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/src/test/DocumentationLayoutTests.cs
  - id: DOC-DIAGRAM-RO
    status: VERIFIED
    evidenceSha256: 4f07ce7bf2e2a0da45c6870bd5a94d254b977a6f8ba533beffec4cbacf5abf82
    base: 3b19a45f7a0339488e7f03acdbdb78bbccb4d983
    expires: 2027-01-03
    reason: "Păstrează diagrama de intrare orientată pe o singură întrebare și explică remedierea."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.DocumentationLayoutTests.WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/src/test/DocumentationLayoutTests.cs
```

</details>

<details>
<summary><strong>Canonical testing strategy</strong></summary>

```yaml
testChanges:
  - id: DOC-STRATEGY-EN
    status: VERIFIED
    evidenceSha256: 9c06635177cd64da6f12ddc7e4611a93188b61da52ec9cbb4fcace08d86f2b5a
    base: 8274722676b3d64b96580dd2d3e7405fb66d42f1
    expires: 2026-12-21
    reason: Check the canonical strategy and navigation from the README and existing guide.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - atf-governance/src/test/ProjectGovernanceTests.cs
```

```yaml
testChanges:
  - id: DOC-STRATEGY-RO
    status: VERIFIED
    evidenceSha256: 960b40d141050bb0edf5db813117011101491bd35cfcad3e578f066079f5852f
    base: 69b5497db23dae4c2f8d066a060f5cb8f6217735
    expires: 2026-12-21
    reason: Verifică documentul canonic și navigarea din README și din ghidul anterior.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes"'
    paths:
      - atf-governance/src/test/ProjectGovernanceTests.cs
```

</details>

## Shared budget for directories

```yaml
testChanges:
  - id: CS-DIRECTORY-COHESION-20261209-EN
    status: VERIFIED
    evidenceSha256: c185c1c7ecf8d8e139937a3218866a4ea2573931a40e65fbc2e4a084bf8be6f1
    base: 82d850fe56de65d82b578000f223d8290498cc54
    expires: 2027-03-09
    reason: Apply the shared limit to indexed documents and authored CSharp directories through NUnit.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    allowDelete: true
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DirectoryCohesion.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/src/main/ArtifactRules.cs
      - atf-governance/src/main/BoundaryRules.cs
      - atf-governance/src/main/Documentation/DocumentationRules.cs
      - atf-governance/src/main/Documentation/EditionAudit.cs
      - atf-governance/src/main/Documentation/MarkdownContent.cs
      - atf-governance/src/main/Documentation/ReadmeRules.cs
      - atf-governance/src/main/Documentation/SharedMarkdownLinks.cs
      - atf-governance/src/main/Documentation/TechnologyRules.cs
      - atf-governance/src/main/DocumentationRules.cs
      - atf-governance/src/main/EditionAudit.cs
      - atf-governance/src/main/EngineRunParity.cs
      - atf-governance/src/main/Evidence/ArtifactRules.cs
      - atf-governance/src/main/Evidence/EngineRunParity.cs
      - atf-governance/src/main/Evidence/ExecutionSource.cs
      - atf-governance/src/main/Evidence/NativeRunEvidence.cs
      - atf-governance/src/main/Evidence/QualifiedShopCohort.cs
      - atf-governance/src/main/Evidence/ReportEvidenceRules.cs
      - atf-governance/src/main/ExecutionSource.cs
      - atf-governance/src/main/GenericNamingRules.cs
      - atf-governance/src/main/MarkdownContent.cs
      - atf-governance/src/main/NativeRunEvidence.cs
      - atf-governance/src/main/Policy/BoundaryRules.cs
      - atf-governance/src/main/Policy/GenericNamingRules.cs
      - atf-governance/src/main/Policy/StandaloneRules.cs
      - atf-governance/src/main/Policy/TestChangeReview.cs
      - atf-governance/src/main/Policy/TestInventoryRules.cs
      - atf-governance/src/main/Program.cs
      - atf-governance/src/main/QualifiedShopCohort.cs
      - atf-governance/src/main/ReadmeRules.cs
      - atf-governance/src/main/ReportEvidenceRules.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/StandaloneRules.cs
      - atf-governance/src/main/TechnologyRules.cs
      - atf-governance/src/main/TestChangeReview.cs
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/DocumentationLayoutTests.cs
      - atf-governance/src/test/GovernanceRulesTests.cs
      - atf-governance/src/test/NativeRunEvidenceTests.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-governance/src/test/ReadmeRulesTests.cs
      - atf-governance/src/test/TechnologyRulesTests.cs
      - atf-reporting/src/test/Report.RenderChecks/Program.cs
      - atf-reporting/src/test/Report.RenderChecks/README.md
      - atf-shop/src/test/ShopReportSession.cs
  - id: CS-DIRECTORY-COHESION-20261209-RO
    status: VERIFIED
    evidenceSha256: a0b995a0e036dcc0561a3a68288a3158c1bc9bf3f0e5e34dfdb9fab07963a7e4
    base: 653b4c365303d62b8bd4a63453949e7ca82d94ce
    expires: 2027-03-09
    reason: Aplică pragul comun în NUnit pentru directoarele CSharp și documentele cu index.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    allowDelete: true
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DirectoryCohesion.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/MarkdownLinkAudit.java
      - atf-governance/src/main/ArtifactRules.cs
      - atf-governance/src/main/BoundaryRules.cs
      - atf-governance/src/main/Documentation/DocumentationRules.cs
      - atf-governance/src/main/Documentation/EditionAudit.cs
      - atf-governance/src/main/Documentation/MarkdownContent.cs
      - atf-governance/src/main/Documentation/ReadmeRules.cs
      - atf-governance/src/main/Documentation/SharedMarkdownLinks.cs
      - atf-governance/src/main/Documentation/TechnologyRules.cs
      - atf-governance/src/main/DocumentationRules.cs
      - atf-governance/src/main/EditionAudit.cs
      - atf-governance/src/main/EngineRunParity.cs
      - atf-governance/src/main/Evidence/ArtifactRules.cs
      - atf-governance/src/main/Evidence/EngineRunParity.cs
      - atf-governance/src/main/Evidence/ExecutionSource.cs
      - atf-governance/src/main/Evidence/NativeRunEvidence.cs
      - atf-governance/src/main/Evidence/QualifiedShopCohort.cs
      - atf-governance/src/main/Evidence/ReportEvidenceRules.cs
      - atf-governance/src/main/ExecutionSource.cs
      - atf-governance/src/main/GenericNamingRules.cs
      - atf-governance/src/main/MarkdownContent.cs
      - atf-governance/src/main/NativeRunEvidence.cs
      - atf-governance/src/main/Policy/BoundaryRules.cs
      - atf-governance/src/main/Policy/GenericNamingRules.cs
      - atf-governance/src/main/Policy/StandaloneRules.cs
      - atf-governance/src/main/Policy/TestChangeReview.cs
      - atf-governance/src/main/Policy/TestInventoryRules.cs
      - atf-governance/src/main/Program.cs
      - atf-governance/src/main/QualifiedShopCohort.cs
      - atf-governance/src/main/ReadmeRules.cs
      - atf-governance/src/main/ReportEvidenceRules.cs
      - atf-governance/src/main/SharedMarkdownLinks.cs
      - atf-governance/src/main/StandaloneRules.cs
      - atf-governance/src/main/TechnologyRules.cs
      - atf-governance/src/main/TestChangeReview.cs
      - atf-governance/src/main/TestInventoryRules.cs
      - atf-governance/src/test/DocumentationLayoutTests.cs
      - atf-governance/src/test/GovernanceRulesTests.cs
      - atf-governance/src/test/NativeRunEvidenceTests.cs
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-governance/src/test/ReadmeRulesTests.cs
      - atf-governance/src/test/TechnologyRulesTests.cs
      - atf-reporting/src/test/Report.RenderChecks/Program.cs
      - atf-reporting/src/test/Report.RenderChecks/README.md
      - atf-shop/src/test/ShopReportSession.cs
```

<details>
<summary><strong>Selenium provider inventory</strong></summary>

```yaml
testChanges:
  - id: SELENIUM-PROVIDER-INVENTORY-EN
    status: VERIFIED
    evidenceSha256: be253e2ea6a6c057d12c76ff46599a2443d0fce60814b282f06c8af174e5c9b6
    allowDelete: false
    base: 7d409f719523a1b543c5dc1941752baab82bbca8
    expires: 2027-01-03
    reason: Recognize both explicit Selenium cases while preserving the common provider selection.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/Policy/TestInventoryRules.cs
  - id: SELENIUM-PROVIDER-INVENTORY-RO
    status: VERIFIED
    evidenceSha256: 2246191fe9d4881fbc7d4ada9696005a3ba3ba95c7ae042d5957f2042a7695cb
    allowDelete: false
    base: 56214344ecc7e75c3d16c061fb530abd23a43e70
    expires: 2027-01-03
    reason: Recognize both explicit Selenium cases while preserving the common provider selection.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/Policy/TestInventoryRules.cs
```

</details>

## Shop route and readable audit

```yaml
testChanges:
  - id: SHOP-REPORT-PARITY-EN
    status: VERIFIED
    evidenceSha256: bf8849da02e85455862f2260a08efba060d5c919995556482c9da49a1030e3b4
    base: 6b5f7f880aabab65aecbe94b409429df08d0aa74
    expires: 2027-01-03
    reason: Preserve the selected product route and make retained Shop checkpoints independently readable.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop/src/main/Flows/CatalogStage.cs
      - atf-shop/src/main/Pages/CatalogPage.cs
      - atf-shop/src/main/Pages/ProductPage.cs
  - id: SHOP-REPORT-PARITY-RO
    status: VERIFIED
    evidenceSha256: 48302c25bd783b119f855be4e2e4531efbbdbe485b6a53bad5d5cc1b88064ecd
    base: c44f7e8dd60871a5927584710f37d366989a9457
    expires: 2027-01-03
    reason: Verifica ruta produsului selectat si face validarile Shop pastrate lizibile pentru audit.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop/src/main/Flows/CatalogStage.cs
      - atf-shop/src/main/Pages/CatalogPage.cs
      - atf-shop/src/main/Pages/ProductPage.cs
```

## CS-SHOP-PARITY-EN

```yaml
testChanges:
  - id: CS-SHOP-PARITY-EN
    status: VERIFIED
    evidenceSha256: 49bd1d073aac8c25b4c90afa9549a7fdfd69f330d0951f851369e2de8aa721ef
    base: b5dc9102c95d5b5811fde2e376a4cbe1219f6c8b
    expires: 2027-01-08
    reason: Apply the approved Shop contract repair and run the existing native gate for its exact protected paths.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop-contracts/src/main/ShopApiRules.cs
      - atf-shop-contracts/src/test/shop-acceptance.json
      - atf-shop/src/main/Configuration/ShopSettings.cs
  - id: CS-SHOP-PARITY-RO
    status: VERIFIED
    evidenceSha256: 1cd7d3d2aa6f57b64638f8b9398397457139660a6c6741f9f758ebd7f93c611e
    base: ce06864c3b7addb116c138aa1dc589496c06e91c
    expires: 2027-01-08
    reason: Aplică remedierea aprobată a contractului Shop și verifică prin poarta nativă căile protejate declarate.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop-contracts/src/main/ShopApiRules.cs
      - atf-shop-contracts/src/test/shop-acceptance.json
      - atf-shop/src/main/Configuration/ShopSettings.cs
```

## CS-SHOP-COMPONENTS-EN

```yaml
testChanges:
  - id: CS-SHOP-COMPONENTS-EN
    status: VERIFIED
    evidenceSha256: 7af0d37c2de99ff36d7f06745eb34a0b9913839e0aa4a82215d3555d727a80d4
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
  - id: CS-SHOP-COMPONENTS-RO
    status: VERIFIED
    evidenceSha256: 62dd051992f1ed92cf450eada2a7fcc9fba5df17bd9161e78091ab66f61ef351
    base: 5f0b793ab7b0ca64ce6267cd15a05cd1f2c0b769
    expires: 2027-01-08
    reason: Aplică schimbarea Shop cerută și verifică exact căile protejate în selecția nativă.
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

## CS-SHOP-CATALOG-EN

```yaml
testChanges:
  - id: CS-SHOP-CATALOG-EN
    status: VERIFIED
    evidenceSha256: b32c2221ad5f0669d893b74d0f4d973d4d525fa348ea235ed88ef09eb404894e
    base: 8c3d2866e107dd88da2d0e3dbe8d9bee5ddb678c
    expires: 2027-01-08
    reason: Expose retained catalog verification and align default selection with the native inventory.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/Program.cs
      - test.ps1
  - id: CS-SHOP-CATALOG-RO
    status: VERIFIED
    evidenceSha256: fcd54eb63631a286e6a37082cfb3a52529b72465346bb54c61edcb384071f2d1
    base: 850c6ad27f100b81fecb776ec21266f6024af9fb
    expires: 2027-01-08
    reason: Expune verificarea catalogului păstrat și alinează selecția implicită cu inventarul nativ.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/src/main/Program.cs
      - test.ps1
```
