# Feedback activ

## Pe scurt

Urmărește lucrările deschise, cu responsabil și criteriu observabil de închidere. Regulile stabile aparțin [guvernanței](../Governance.md).

| ID | Prioritate | Responsabil | Acțiune și criteriu de închidere |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Păstrează duratele măsurate la pornire, pregătire, eliberare și închiderea raportului și verifică prezența etapelor așteptate |
| F-034 | P2 | [Raportare](../../atf-reporting/README.md) | Califică cele șase cazuri existente pe ambele motoare. Păstrează TRX, audit și Extent validate de runner și compară selecțiile. Respinge un TRX străin și nume de produs contradictorii |
| F-039 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru trimiterile matricei și selecțiile NUnit.. [Domeniul reviziei](Testing_Selection_Review.md) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Indică fișierul cu UTF-8 invalid. Un test cu surse mixte trebuie să păstreze citările valide și să respingă sursele invalide selectate explicit |

<details>
<summary><strong>Revizia schimbării protejate pentru dovezile rulării</strong></summary>

```yaml
testChanges:
  - id: F-034-RO-RUN
    status: ACTIVE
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
