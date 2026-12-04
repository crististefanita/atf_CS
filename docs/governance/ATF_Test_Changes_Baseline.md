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
| `ACTIVE` | Alege baza Git completă, termenul, motivul, filtrul nativ și căile schimbate exact | O decizie explicită pentru fiecare control care include ștergeri |
| `VERIFIED` | Mută în registru controlul revizuit, cu hash-ul pachetului de dovezi | Rezultate TRX originale de acceptare și refuz, legate de sursa revizuită |
| Expirat | Păstrează istoricul și deschide un control nou pentru lucrările următoare | Bază, selecție și dovezi noi |

Responsabilul modulului verifică modificările exacte. Responsabilul
guvernanței verifică refuzul independent, remedierea și dovezile înainte de
promovare. Soluția .NET este echivalentă cu F-079 din Java și urmează modelul registrului J1.

## Înregistrează și verifică dovada nativă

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
