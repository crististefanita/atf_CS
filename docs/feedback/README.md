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
<summary><strong>Revizia diagramelor de intrare</strong></summary>

```yaml
testChanges:
  - id: DOC-DIAGRAM-RO
    status: ACTIVE
    base: 3b19a45f7a0339488e7f03acdbdb78bbccb4d983
    expires: 2027-01-03
    reason: "Păstrează diagrama de intrare orientată pe o singură întrebare și explică remedierea."
    proof: 'dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --filter "FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.ExplicitTestChangeScopeUsesSharedGate|FullyQualifiedName=Atf.Governance.Checks.DocumentationLayoutTests.WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits"'
    paths:
      - atf-governance/bridge/src/main/java/com/atf/governance/bridge/DocumentationProfile.java
      - atf-governance/src/test/DocumentationLayoutTests.cs
```

</details>
