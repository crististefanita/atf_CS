# Feedback activ

## Pe scurt

Urmărește lucrările deschise, cu responsabil și criteriu observabil de închidere. Regulile stabile aparțin [guvernanței](../Governance.md).

| ID | Prioritate | Responsabil | Acțiune și criteriu de închidere |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Păstrează duratele măsurate la pornire, pregătire, eliberare și închiderea raportului și verifică prezența etapelor așteptate |
| F-039 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru trimiterile matricei și selecțiile NUnit. [Domeniul reviziei](Testing_Selection_Review.md) |
| F-040 | P2 | [Guvernanță](../Governance.md) | Păstrează refuzul și remedierea native pentru profilul comun al selectorilor RAG. [Domeniul reviziei](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Citează doar surse din commitul Git și aliniază cititorul nativ cu revizia folosită de pilot. [Acceptanță](#rag-source-admission) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Indică fișierul cu UTF-8 invalid. Un test cu surse mixte trebuie să păstreze citările valide și să respingă sursele invalide selectate explicit |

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

Închis la 9 decembrie 2026. Cele șase scenarii NUnit existente au trecut pe fiecare motor. Comparația nativă a admis aceleași dovezi de business în aceeași ordine. Testele de admitere acoperă fișierele TRX străine și numele de produs contradictorii. [Manifestul cohortei](../../artifacts/reports/shop-pliers-20261209/manifest.json) · [Testele native de admitere](../../atf-governance/src/test/NativeRunEvidenceTests.cs)
