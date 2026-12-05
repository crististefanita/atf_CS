# Registrul local al modificărilor testelor

## Pe scurt

Registrul identifică verificările deținute de proiect. [Registrul bibliotecilor comune](https://github.com/crististefanita/atf_j0/blob/main/docs/governance/ATF_Test_Changes_Baseline.md) stabilește controalele la producător.

## Controale locale

- [Guvernanța proiectului C# și a documentației](../../atf-governance/src/test/ProjectGovernanceTests.cs). Păstrați regulile NUnit, inventarele proiectelor .NET și admiterea dovezilor la responsabilii C#. Puntea Java păstrează contractul publicat.
- [Contractul documentelor](../../atf-governance/src/test/DocumentationLayoutTests.cs). Controlul păstrează probele de respingere și de remediere.

[Căile declarate](../../config/test-change-paths.txt) acoperă sursele de test, configurarea rulării și compilării, datele Shop și cele două punți Java. Profilul omite ieșirile de compilare ignorate de Git doar în directoarele declarate. Intrările urmărite acolo rămân sub control.

## Dovada unei modificări

| Stare | Acțiunea responsabilului | Dovada cerută |
|---|---|---|
| `DRAFT` | Păstrează baza originală, căile și selecția nativă | Obține dovezile originale de refuz și remediere |
| `ACTIVE` | Alege baza Git completă, termenul, motivul, filtrul nativ și căile schimbate exact | O decizie explicită pentru fiecare control care include ștergeri |
| `VERIFIED` | Mută în registru controlul revizuit, cu hash-ul pachetului de dovezi | Rezultate TRX originale de acceptare și refuz, legate de sursa revizuită |
| Expirat | Păstrează istoricul și deschide un control nou pentru lucrările următoare | Bază, selecție și dovezi noi |

Responsabilul modulului verifică modificările exacte. Responsabilul
guvernanței verifică refuzul independent, remedierea și dovezile înainte de
promovare. Acesta este controlul local pentru dovezile native NUnit.

## Înregistrează și verifică dovada nativă

- Înainte de compilare, verifică baza literală și lista exactă a căilor modificate.
  Confirmă selecția controlului pentru refuz și selecția declarată pentru acceptare.
- Compilează puntea Java verificată și proiectele NUnit cu dependențele fixate.
- Specifică hash-ul complet al bazei și păstrează arhiva și rezultatele TRX native în afara copiei de lucru.
- Setează `$control` la ID-ul activ și `$scope` la un fișier extern nou. Folosește același identificator pregătit pentru ambele rulări native.
- Retrage temporar aprobarea activă pentru a demonstra refuzul. Rulează același filtru într-un director separat, apoi restabilește aprobarea înainte de arhivare.
- Folosește căile TRX originale pentru `$acceptedReport` și `$rejectedReport`. Curăță variabilele temporare de mediu după revizie.

<details>
<summary>Comenzi pentru revizia Git exactă și dovada nativă</summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base -
$env:ATF_TEST_CHANGE_RUN_STAMP = dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes prepare $base - $control $scope
$env:ATF_TEST_CHANGE_BASE_REF = $base
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate --results-directory $acceptedDirectory --logger 'trx;LogFileName=governance.trx'
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes record $base $archive $control $scope $acceptedReport $rejectedReport
dotnet run --project atf-governance/src/main -c Release --no-build -- --test-changes check $base $archive
```

</details>

Rularea obișnuită de componente verifică integrarea locală. Variabila
`ATF_TEST_CHANGE_BASE_REF` activează explicit controlul Git în testul nativ.
Poți indica o arhivă existentă cu `ATF_TEST_CHANGE_EVIDENCE_DIRECTORY`.

[Feedback activ](../feedback/README.md) · [Guvernanța bibliotecilor](https://github.com/crististefanita/atf_j0/blob/main/docs/governance/ATF_Governance_Library.md).

## Controale verificate

Refuzul și rularea după remediere au fost arhivate pentru fiecare domeniu Git exact.

| Control | Commit Git testat | Dovadă |
|---|---|---|
| F-038-EN | [7b6af72559c7](https://github.com/crististefanita/atf_CS/tree/7b6af72559c75d256c52557cb72f9c11668aa8c9) | `1696510c53dc` |
| F-038-RO | [c9b00a006d25](https://github.com/crististefanita/atf_CS/tree/c9b00a006d25d95df2568c2a2b479704f2befdf9) | `53ed25ee2476` |

- Deschide `receipts/<evidenceSha256>/receipt.properties` în arhiva externă, folosind hash-ul complet de mai jos.
- Manifestul identifică `scope.properties` și rapoartele originale `rejected-*.trx` și `passing-*.trx`.

<details>
<summary><strong>Dovezile TRX de refuz și remediere</strong></summary>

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

F-037 păstrează refuzul NUnit original și acceptarea după remediere pentru fiecare bază Git. Hash-ul identifică cele două rapoarte originale și domeniul exact al sursei.

<details>
<summary>Controale verificate — NUnit și domeniul exact</summary>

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
