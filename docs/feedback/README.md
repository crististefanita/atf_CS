# Feedback activ

## Pe scurt

Urmărește lucrările deschise, cu responsabil și criteriu observabil de închidere. Regulile stabile aparțin [guvernanței](../Governance.md).

| ID | Prioritate | Responsabil | Acțiune și criteriu de închidere |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Păstrează duratele măsurate la pornire, pregătire, eliberare și închiderea raportului și verifică prezența etapelor așteptate |
| F-034 | P2 | [Raportare](../../atf-reporting/README.md) | Califică cele șase cazuri existente pe ambele motoare. Păstrează TRX, audit și Extent validate de runner și compară selecțiile. Respinge un TRX străin și nume de produs contradictorii |
| F-039 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru trimiterile matricei și selecțiile NUnit. [Domeniul reviziei](Testing_Selection_Review.md) |
| F-040 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru profilul comun al selectorilor RAG. [Domeniul reviziei](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Păstrează dovezile de refuz și remediere pentru schimbările protejate ale pilotului. Leagă dovezile de paritate nativă și reluare. [Domeniul reviziei](Testing_Selection_Review.md#langgraph-pilot-scope) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Indică fișierul cu UTF-8 invalid. Un test cu surse mixte trebuie să păstreze citările valide și să respingă sursele invalide selectate explicit |

<details>
<summary><strong>Verificarea guvernanței catalogului UI</strong></summary>

```yaml
testChanges:
  - id: UI-DOC-RO
    status: ACTIVE
    base: dfb881fee8e8cf5c941645971d421e9b6ce0e519
    expires: 2027-01-03
    reason: "Verifică dacă documentația UI reflectă metodele publice din UiActions."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
```

</details>
