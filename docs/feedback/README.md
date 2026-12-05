# Feedback activ

## Pe scurt

Urmărește lucrările deschise, cu responsabil și criteriu observabil de închidere. Regulile stabile aparțin [guvernanței](../Governance.md).

| ID | Prioritate | Responsabil | Acțiune și criteriu de închidere |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Păstrează duratele măsurate la pornire, pregătire, eliberare și închiderea raportului și verifică prezența etapelor așteptate |
| F-034 | P2 | [Raportare](../../atf-reporting/README.md) | Califică cele șase cazuri existente pe ambele motoare. Păstrează TRX, audit și Extent validate de runner și compară selecțiile. Respinge un TRX străin și nume de produs contradictorii |
| F-039 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru trimiterile matricei și selecțiile NUnit. [Domeniul reviziei](Testing_Selection_Review.md) |
| F-040 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru profilul comun al selectorilor RAG. [Domeniul reviziei](Testing_Selection_Review.md#rag-selection-scope) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Indică fișierul cu UTF-8 invalid. Un test cu surse mixte trebuie să păstreze citările valide și să respingă sursele invalide selectate explicit |

<details>
<summary><strong>Verificarea API-ului din exemplele UI</strong></summary>

```yaml
testChanges:
  - id: UI-API-RO
    status: ACTIVE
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
