# Feedback activ

## Pe scurt

Urmărește lucrările deschise, cu responsabil și criteriu observabil de închidere. Regulile stabile aparțin [guvernanței](../governance/Governance.md).

| ID | Prioritate | Responsabil | Acțiune și criteriu de închidere |
|---|---|---|---|
| F-039 | P2 | [Guvernanță](../governance/Governance.md) | Păstrează refuzul și remedierea native pentru trimiterile matricei și selecțiile NUnit. [Domeniul reviziei](Testing_Selection_Review.md) |
| F-040 | P2 | [Guvernanță](../governance/Governance.md) | Păstrează refuzul și remedierea native pentru profilul comun al selectorilor RAG. [Domeniul reviziei](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Citează doar surse din commitul Git și aliniază cititorul nativ cu revizia folosită de pilot. [Acceptanță](#rag-source-admission) |
| <a id="shop-order-id-type"></a>F-045 | P2 | [Contracte Shop](../../atf-shop-contracts/README.md) | Acceptă în NUnit un ID de comandă textual nevid și respinge o valoare booleană. [Regulă](../../atf-shop-contracts/src/main/ShopApiRules.cs#L62) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Indică fișierul cu UTF-8 invalid. Un test cu surse mixte trebuie să păstreze citările valide și să respingă sursele invalide selectate explicit |

F-032 închis. [Verificările de componentă NUnit](../../atf-nunit/src/test/LifecycleTests.cs) verifică măsurarea fazelor browserului și a deschiderii și închiderii raportului.

<a id="rag-source-admission"></a>

## F-041 · Admiterea surselor Git

Cititorul nativ poate cita un Markdown ignorat din `docs/` chiar dacă starea Git verificată de pilot este curată. Folosește revizia verificată drept inventar și citește fișierele obișnuite direct din obiectele Git.

| Verificare | Acceptanță |
| --- | --- |
| Regăsire nativă | Păstrează un document eligibil din commit. Exclude fișierele ignorate, cele neurmărite, adăugirile din index și legăturile Git. |
| Selectare explicită | Respinge căile care lipsesc din commitul verificat și numește în diagnostic calea respinsă. |
| Reluare | Leagă citările de octeții din același commit folosit de pilot. Editările locale lasă fragmentele intacte. Un commit nou cere o captură nouă. |

Păstrează inventarul de dovezi și verdictul reținut de pilot. Aplică F-036 la decodarea UTF-8 a fișierelor admise.

[Cititorul nativ](../../atf-rag/src/main/SourceRetrieval.cs) · [Pilotul](../../atf-rag/pilot/pilot.mjs) · [Verificările surselor](../../atf-rag/src/test/SourceRetrievalTests.cs)

## F-034 · Dovezile complete Shop

Închis după ce cele șase scenarii NUnit au trecut pe ambele motoare cu aceleași dovezi de business, în aceeași ordine. [Manifestul calificării](../../artifacts/reports/shop-pliers-20261209/manifest.json)

Testele de admitere resping fișierele TRX străine și numele de produs contradictorii. [Testele native de admitere](../../atf-governance/src/test/NativeRunEvidenceTests.cs)

<details>
<summary><strong>Control tehnic pentru adoptarea Reporting</strong></summary>

```yaml
testChanges:
  - id: CS-REPORTING-J35-EN
    status: ACTIVE
    base: 09cd5e810a5be7d7059c2dfdd6743537b4ba0ffa
    expires: 2027-01-16
    reason: Select the original producer-qualified Reporting pair and verify the loaded bridge coordinate and exact artifact bytes.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    paths:
      - lib/library-provenance.json
      - atf-reporting/bridge/pom.xml
      - atf-reporting/bridge/src/main/java/com/atf/reporting/bridge/Bridge.java
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-reporting/src/test/ReportAdapterTests.cs
  - id: CS-REPORTING-J35-RO
    status: ACTIVE
    base: fcbd648fdcafbf9151592f704e6ed6edb81a017f
    expires: 2027-01-16
    reason: Select the original producer-qualified Reporting pair and verify the loaded bridge coordinate and exact artifact bytes.
    proof: dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate
    paths:
      - lib/library-provenance.json
      - atf-reporting/bridge/pom.xml
      - atf-reporting/bridge/src/main/java/com/atf/reporting/bridge/Bridge.java
      - atf-governance/src/test/ProjectGovernanceTests.cs
      - atf-reporting/src/test/ReportAdapterTests.cs
```

</details>

<details>
<summary><strong>Aprobarea alinierii contractului Shop</strong></summary>

```yaml
testChanges:
  - id: CS-SHOP-PARITY-RO
    status: ACTIVE
    base: ce06864c3b7addb116c138aa1dc589496c06e91c
    expires: 2027-01-08
    reason: Aplică remedierea aprobată a contractului Shop și verifică prin poarta nativă căile protejate declarate.
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-shop-contracts/src/main/ShopApiRules.cs
      - atf-shop-contracts/src/test/shop-acceptance.json
      - atf-shop/src/main/Configuration/ShopSettings.cs
```

</details>
