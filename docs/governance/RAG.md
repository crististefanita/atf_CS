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

- [Extragerea citărilor](../../atf-rag/README.md)
- [Guvernanța dovezilor](Governance.md)
- [Catalogul de rapoarte](../../artifacts/README.md)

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

[Feedback activ](../feedback/README.md)

## Rulează verificările potrivite

Alege rândul care acoperă comportamentul modificat. Revizuiește schimbările la testele protejate pe baza Git exactă și cu dovezile native originale.

[Registrul schimbărilor de teste](ATF_Test_Changes_Baseline.md)

| Ce verifici | Selector nativ | Sursa testului |
|---|---|---|
| Schimbări în căutare, domeniu sau intervalele citărilor | `SourceRetrievalTests` | [Sursă](../../atf-rag/src/test/SourceRetrievalTests.cs) |
| Schimbări în admiterea TRX, motor sau comparații | `NativeRunEvidenceTests` | [Sursă](../../atf-governance/src/test/NativeRunEvidenceTests.cs) |
| Schimbări în ghid, legături sau diagrame | `ProjectGovernanceTests` | [Sursă](../../atf-governance/src/test/ProjectGovernanceTests.cs) |
| Schimbări în rutarea grafului, checkpoint sau paritatea nativă | `node --test pilot.test.mjs` | [Sursă](../../atf-rag/pilot/pilot.test.mjs) |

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

<a id="langgraph-review"></a>

## Pilot LangGraph

Pilotul opțional se oprește după căutarea nativă și se reia într-un proces nou. Verifică dovezile originale cu comanda proiectului și trimite un rezultat acceptat către revizia umană.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Inputs["Intrări fixate"] -->|caută| Cite["Referințe native"]
    Cite -->|salvează| State["Checkpoint"]
    State -->|reia| Verify["Verificare nativă"]
    Verify -->|acceptă| Human["Revizie umană"]
    Verify -->|respinge| Stop["Refuz"]
```

<details>
<summary><strong>Legendă — checkpoint și decizie</strong></summary>

- Checkpoint-ul leagă commitul, selecția, politica, dovezile și executabilul pregătit. Păstrează căile referințelor, amprentele și intervalele de linii.
- Reluarea verifică aceleași intrări înaintea oricărei verificări native. O intrare schimbată produce un refuz și păstrează checkpoint-ul.
- Verdictul nativ acceptat devine `HUMAN_REVIEW`. Refuzul dovezilor rămâne `NATIVE_REFUSAL`.
- CS folosește `--verify-run`. Verdictul acoperă motorul selectat, Extent, auditul și TRX-ul nativ.

</details>

<details>
<summary><strong>Referințe — implementare și modelul de checkpoint</strong></summary>

- [Implementarea pilotului](../../atf-rag/pilot/pilot.mjs)
- [Verificări de componentă și reluare nativă](../../atf-rag/pilot/pilot.test.mjs)
- [LangGraph](https://docs.langchain.com/oss/javascript/langgraph/persistence)

</details>

<details>
<summary><strong>Cazuri de acceptare ale pilotului</strong></summary>

| Scenariu | Rezultat așteptat |
|---|---|
| Dovezi originale | Graful și comanda nativă dau același verdict și cod de ieșire |
| Dovezi schimbate după pauză | Reluarea se oprește cu `PILOT-INPUT-CHANGED` înainte de verificarea nativă |
| Proces întrerupt | Un proces nou refolosește referințele salvate. O reluare încheiată returnează rezultatul păstrat |

</details>

<details>
<summary><strong>Pregătește executabilul, rulează testele de componentă, apoi oprește și reia pilotul</strong></summary>

- Folosește Node.js 22 sau mai nou.
- Rulează comenzile dintr-un checkout Git curat.
- Folosește un director extern nou pentru copia pilotului, checkpoint și rezultat. Păstrează rapoartele originale separat.

```powershell
$runDir = (Resolve-Path '<existing-external-work-directory>').Path
$pilot = Join-Path $runDir 'pilot'
Copy-Item 'atf-rag/pilot' -Destination $pilot -Recurse
npm --prefix $pilot ci --ignore-scripts
npm --prefix $pilot test

$checkpoint = Join-Path $runDir 'review.checkpoint.json'
./build.ps1 -Locked
$runtime = (Get-Command dotnet).Source
$assembly = 'atf-governance/src/main/bin/Release/net10.0/Atf.Governance.dll'
$inputs = @('--runtime', $runtime, '--assembly', $assembly, '--engine', 'playwright', '--evidence', '<original-report-directory>', '--trx', '<original-trx>', '--query', 'order total browser api')
node "$pilot/pilot.mjs" pause --checkpoint $checkpoint @inputs
node "$pilot/pilot.mjs" resume --checkpoint $checkpoint @inputs
```

</details>

<details>
<summary><strong>Reluare cu dovezile native originale</strong></summary>

Setează `ATF_PILOT_NATIVE_CASE` la un descriptor JSON din directorul extern de revizie. Rulează aceeași comandă de test cu variabila definită pentru a adăuga comparația nativă în procese separate.

- `root`, `runtime` și `nativeArgs` identifică proiectul și comanda nativă directă.
- `pilotArgs` cuprinde aceleași intrări de revizie. `expectedExitCode` consemnează rezultatul nativ așteptat.
- `checkpoint` și `changedCheckpoint` indică fișiere încă nefolosite. `changedFile` este calea relativă către un fișier original, modificat într-o copie de test.

</details>
