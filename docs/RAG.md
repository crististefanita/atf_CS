# RAG și revizia dovezilor

## Pe scurt

Folosește retrieval-ul pentru fragmente exacte din surse și guvernanța pentru a verifica dovezile originale ale unei afirmații. Operatorul consultă ambele rezultate când decide ce publică.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Sources["Surse"] -->|extrage| Cite["Citări"] -->|informează| Review["Revizie"]
    Proof["Dovadă nativă"] -->|validează| Verdict["Verdict"] -->|informează| Review
    Review -->|sprijină| Human["Decizie umană"]
```

<details>
<summary><strong>Legendă — dovezi și autoritate</strong></summary>

- Citările păstrează calea, SHA-256, intervalul inclusiv și fragmentul original. Potrivirea lexicală ajută la găsirea materialului relevant.
- Runnerul nativ furnizează rezultatul. Verificatorul stabilește dacă dovada originală aparține rulării selectate.
- Operatorul verifică sensul și prezentarea înainte de publicare.

</details>

<details>
<summary><strong>Referințe — surse, revizie și publicare</strong></summary>

- [Extragerea citărilor](../atf-rag/README.md)
- [Guvernanța dovezilor](Governance.md)
- [Catalogul de rapoarte](../artifacts/README.md)

</details>

## Etapele reviziei

| Etapă | Ce folosești | Rezultat |
|---|---|---|
| Extragere | O întrebare precisă și inventarul surselor publice | Citări UTF-8 exacte |
| Selecție | Cazul Shop și furnizorul așteptat | Domeniu precis pentru revizie |
| Verificare | Extent, auditul și TRX-ul originale ale aceleiași rulări | Verdict pentru metoda, motorul și observațiile proprii cazului |
| Comparare | Dovezile Playwright și Selenium admise | Comparații de business ordonate între furnizori |
| Revizie | Raportul original și verdictul verificării | Decizia operatorului privind publicarea |

<details>
<summary><strong>Ce se califică drept dovadă</strong></summary>

- Leagă HTML-ul, auditul și TRX-ul originale de motor și metodă. Consultă invocările reale din TRX alături de contoare.
- Folosește admiterea selecției pentru TRX-ul filtrat și directorul de rapoarte configurat. Folosește verificarea rulării când indici explicit directorul complet de rapoarte.
- Leagă dovezile `UI_ONLY` și UI/API de cazurile lor. Fiecare caz selectat furnizează observațiile și comparațiile sale.
- Compară Playwright și Selenium ca rulări originale separate. Revizuiește prezentarea în raportul Extent original.
- Păstrează dovezile auxiliare în afara copiei de lucru. Catalogul de rapoarte deține HTML-ul reținut.

</details>

Pentru un scor de revizie, consemnează verdictul, motivarea și limitele alături de citări. Reverifică octeții fișierului și intervalul înainte de a folosi o citare dintr-o revizie anterioară.

[Feedback activ](feedback/README.md)

## Rulează verificările potrivite

Alege rândul care acoperă comportamentul modificat. Revizuiește schimbările la testele protejate pe baza Git exactă și cu dovezile native originale.

[Registrul schimbărilor de teste](governance/ATF_Test_Changes_Baseline.md)

| Ce verifici | Selector nativ | Sursa testului |
|---|---|---|
| Schimbări în căutare, domeniu sau intervalele citărilor | `SourceRetrievalTests` | [Sursă](../atf-rag/src/test/SourceRetrievalTests.cs) |
| Schimbări în admiterea TRX, motor sau comparații | `NativeRunEvidenceTests` | [Sursă](../atf-governance/src/test/NativeRunEvidenceTests.cs) |
| Schimbări în ghid, legături sau diagrame | `ProjectGovernanceTests` | [Sursă](../atf-governance/src/test/ProjectGovernanceTests.cs) |

<details>
<summary><strong>Selecții native de teste</strong></summary>

```powershell
./build.ps1 -Locked

# Retrieval
dotnet test atf-rag/src/test/Atf.Rag.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName~Atf.Rag.Checks.SourceRetrievalTests'

# Evidence
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName~Atf.Governance.Checks.NativeRunEvidenceTests'

# Documentation
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes'
```

</details>

## Comenzi de citire

<details>
<summary><strong>Extrage context și verifică dovezi existente</strong></summary>

Pornește comenzile din rădăcina proiectului. Înlocuiește substituenții cu căi explicite către fișiere sau directoare existente. Salvează rezultatul reviziei în afara copiei de lucru.

```powershell
./build.ps1 -Locked
dotnet run --project atf-governance/src/main -c Release --no-build -- --retrieve 'order evidence'
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-run playwright '<playwright-reports>' '<playwright-trx>'
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-selection playwright '<playwright-trx>'
dotnet run --project atf-governance/src/main -c Release --no-build -- --compare-runs '<playwright-reports>' '<playwright-trx>' '<selenium-reports>' '<selenium-trx>'
```

</details>

## Pilot LangGraph opțional

Un pilot poate rula în paralel cu fluxul actual și compara deciziile pe aceleași intrări păstrate. Folosește noduri deterministe pentru validarea intrărilor, citări și verificarea nativă. Trimite rezultatul spre revizie umană.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Inputs["Intrări fixate"] -->|extrage| Cite["Citări"] -->|alimentează| Verify["Control nativ"]
    Verify -->|acceptă| Human["Revizie umană"]
    Verify -->|respinge| Stop["Refuz"]
```

<details>
<summary><strong>Legendă — punct de reluare</strong></summary>

- Înregistrează referința la pachet, commitul, selecția și hash-urile politicii și dovezilor.
- Salvează ID-ul rulării și rezultatele etapelor într-un punct de reluare extern. Reverifică hash-urile intrărilor la reluare.
- Trimite dovezile lipsă, intrările modificate și refuzul nativ spre revizie. Verdictul favorabil furnizează dovezi operatorului.

</details>

<details>
<summary><strong>Referințe — modele pentru pilot</strong></summary>

- [Graful și rutarea LangGraph](https://docs.langchain.com/oss/python/langgraph/graph-api)
- [Punctele de reluare LangGraph](https://docs.langchain.com/oss/python/langgraph/persistence)

</details>

<details>
<summary><strong>Cazuri de acceptanță ale pilotului</strong></summary>

| Situație | Observație așteptată |
|---|---|
| Intrări originale | Traseul și verdictul coincid cu revizia nativă |
| Dovadă sau sursă modificată | Reluarea se oprește și indică intrarea modificată |
| Etapă întreruptă | Dovezile etapelor încheiate se reutilizează după validare. Reluarea produce un singur rezultat logic |

Păstrează dovada comparației alături de rezultatele externe înainte de a lua în calcul folosirea curentă a pilotului.

</details>
