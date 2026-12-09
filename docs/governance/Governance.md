# Guvernanță constructivă

O constatare indică responsabilul, linia sursei sau contractul artefactului și remedierea.

| Verificare | Rezultat așteptat |
|---|---|
| Control negativ | Eșuează pentru defectul urmărit |
| Exemplu reparat | Trece sub aceeași regulă |

## Cum tratăm o constatare?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Owned source"] -->|supports| Contract["Declared contract"] -->|rejects drift| Finding["Repair hint"] -->|recheck| Repair["Restored example"]
```

<details>
<summary><strong>Legendă — sursă, contract și remediere</strong></summary>

- Declarațiile live susțin contractul documentat.
- Verificarea limitată respinge abaterea și oferă o indicație de remediere cu responsabil.
- Reverificarea exemplului reparat închide abaterea concretă, fără a demonstra toate proprietățile semantice sau vizuale.

</details>

<details>
<summary>Referințe</summary>

- [atf-governance](../../atf-governance/README.md)
- [Politica documentației](Documentation.md)

</details>

- Repară documentul, declarația sau dovada indicată de constatare.
- Păstrează controlul eșuat original și demonstrează cazul reparat.
- Reconciliază criteriul în feedback după verificările native și ale edițiilor.

[Standardul documentației](Documentation.md) deține compoziția lizibilă. [Regulile README](../../atf-governance/src/main/Documentation/ReadmeRules.cs) protejează inventarele selectate; [Profilul Markdown CS](../../atf-governance/src/main/Documentation/DocumentationRules.cs) verifică orientarea și limitele de proză.

[Puntea comună](../../atf-governance/src/main/Documentation/SharedMarkdownLinks.cs) aplică regulile bibliotecii pentru structură, diagrame și legături.

Selecția NUnit aplică și pragul J0 de opt fișiere C# pe director. Grupurile Markdown au index și cel mult opt intrări directe.

| Responsabil | Domeniu | Dovadă nativă |
|---|---|---|
| Governance Kit publicat | Navigare Markdown și modificări protejate ale testelor | Verifică rutele, domeniul Git exact și rezultatele native asociate |
| Atf.Governance | Responsabilitate Roslyn, graful soluției și selecția testelor | Respinge referințele externe și proprietarii locali lipsă |
| Verificări Shop | Cazurile selectate și ambii furnizori | Descoperă aceleași șase identități într-o singură suită |
| Auditul edițiilor | Structura EN/RO și octeții surselor comune | Auditează cele două rădăcini după buildul blocat |

<details>
<summary><strong>Catalogul regulilor și remedierea constructivă</strong></summary>

| Regulă | Situație respinsă | Direcție de remediere |
|---|---|---|
| SDK-OWNER / PROJECT-EDGE | SDK sau dependență în responsabilul greșit | Folosește contractul UI neutru |
| MODULE-LAYOUT | Sursă sau proiect în afara modulului de la rădăcină | Folosește `src/main` sau `src/test` din modulul responsabil |
| BUILD-POLICY | Fișiere duplicate la rădăcină sau setări diferite de compilare și restaurare | Folosește proprietățile comune și ordinea standard a importurilor SDK |
| NAMESPACE-PATH / TEST-SCOPE | Namespace divergent sau teste în producție | Restabilește responsabilitatea modulului/sursei |
| CODE-ENGLISH / GENERIC-NAME | Cod localizat sau identitate numerotată | Identificatori/comentarii în engleză; nume reutilizabile |
| LIBRARY-ORIGIN | Publicație fizică sau încărcată diferită | Restaurează perechea originală |
| DOC-README-SHAPE / ORIENTATION / FACTS | Orientare lipsă, ascunsă sau deplasată | Scop, graniță și verificare vizibile |
| DOC-README-STACK / ANCHOR / TABLE | Inventar deschis sau incorect | Secțiune închisă și ancore stabile |
| DOC-TECHNOLOGY | Selecție absentă/veche sau domeniu greșit | Urmează declarațiile fizice |
| DOC-DIRECTION / DIAGRAM-SIZE / LABEL / EDGE | Flux prea mare sau neexplicat | Concepte orizontale compacte și relații numite |
| DOC-DIAGRAM-STYLE / DOC-LEGEND-BULLETS | Lipsește profilul de așezare sau legenda lizibilă | Folosește profilul compact documentat și două până la cinci puncte în legendă |
| DOC-LEGEND | Legendă împrumutată din altă secțiune | Legendă imediată închisă pentru diagrama respectivă |
| DOC-PROSE / PROSE-RUN | Text dens împărțit pe linii sau paragrafe repetate | Liste, tabele compacte sau diagrame explicate |
| DOC-TABLE / STYLE | Tabel incorect sau prezentare injectată | Markdown semantic și celule limitate |
| DOC-COMMAND / FENCE / DISCLOSURE | Comenzi vizibile sau blocuri incorecte | Detalii operaționale închise și blocuri tipizate |
| DOC-LINK | Trimitere absentă sau specifică stației | Legătură relativă către responsabil |
| EDITION-STRUCTURE / LANGUAGE / CODE | Secțiuni lipsă, cod diferit sau narațiune netradusă | Ierarhie, secțiuni, legături și octeți pereche |
| TEST-INVENTORY | Sursa, scriptul și numerele vizibile diferă | Reconciliază selecția executabilă |
| TEST-CHANGE / TEST-PROOF | Cale protejată fără control curent sau dovadă originală | Urmează [registrul de modificări ale testelor](ATF_Test_Changes_Baseline.md) |
| ARTIFACT-SNAPSHOT / RENDER-READABILITY | Snapshot schimbat sau confirmare de randare invalidă | Recalifică octeții și geometria |
| REPORT-EVIDENCE | Insignele verzi contrazic valori/acțiuni | Restabilește sensul comparațiilor și ordinea |

</details>

## Ce stabilesc verificările

| Verificare | Stabilește | Rămâne separat |
|---|---|---|
| Verificări de sursă/componentă | Responsabilități declarate, refuzuri controlate și comportament reparat | Dovada completă MSBuild/a limbajului |
| CLI pentru ediții pereche | Aceleași căi/octeți, blocuri, legături și ierarhie | Calitatea completă a traducerii naturale |
| Admiterea artefactului | Confirmări native/de randare exacte și semantica sursei păstrate | Rularea nouă a aplicației |
| Rularea Shop curentă | Motorul, hash-ul HTML original, șase rezultate native și comparațiile UI/API obligatorii | Inspecția vizuală |
| Paritatea motoarelor | Aceeași ordine pentru acțiuni, așteptări nominale și formele rutelor HTTP | Identificatori, durate și capturi ale fiecărei rulări |
| Inspecția cititorului | Aranjare observată, încadrare și diagrame utile | Garanția universală de browser sau business |

- Roslyn distinge referințele SDK de șirurile din datele de test.
- Verificările Markdown inspectează paragrafele complete, ambii delimitatori și legenda de lângă fiecare diagramă.
- Puntea Java verificată alocă două minute auditului Markdown și șase minute reviziei Git a testelor. Biblioteca limitează fiecare operație Git.
- [Registrul de modificări ale testelor](ATF_Test_Changes_Baseline.md) păstrează modificările Git revizuite și dovezile lor native.

<details>
<summary><strong>Auditează edițiile reale după build-ul blocat</strong></summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --audit-editions <english-root> <romanian-root>
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-run playwright <report-directory> <Application.trx>
dotnet run --project atf-governance/src/main -c Release --no-build -- --compare-runs <playwright-report-directory> <playwright-trx> <selenium-report-directory> <selenium-trx>
```

</details>

## Dovezile au responsabil, nu sunt presupuse

- Selecția testelor urmează adnotările, scriptul de rulare și tabelul vizibil de testare.
- Admiterea artefactului leagă HTML-ul exact, publicația originală, revizia și confirmările.
- Verificarea rulării curente potrivește cazurile din audit cu fișierul TRX original al aplicației.
- Regulile semantice cer comparații HTTP originale pentru trei cazuri și păstrează scopul exclusiv UI pentru celelalte.
- Verificarea motoarelor compară în ordine înregistrările din rapoartele originale calificate independent.
- Interacțiunea secțiunilor și geometria 1440/1100 px aparțin unei confirmări separate.

[Registrul modificărilor testelor](ATF_Test_Changes_Baseline.md) leagă verificările locale de dovada nativă.
