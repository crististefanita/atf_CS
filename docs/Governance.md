# Guvernanță constructivă

O constatare indică responsabilul sursei, linia sau contractul artefactului și remedierea.
Controalele negative independente trebuie să eșueze pentru defectul urmărit; exemplul
reparat trebuie să treacă fără slăbirea regulii.

## Cum tratăm o constatare?

```mermaid
flowchart LR
    Source["Owned source"] -->|supports| Contract["Declared contract"] -->|rejects drift| Finding["Repair hint"] -->|recheck| Repair["Restored example"]
```

<details>
<summary>Legendă — sursă, contract și remediere</summary>

Declarațiile live susțin contractul documentat. Verificarea limitată respinge abaterea și oferă o indicație de remediere cu responsabil. Reverificarea exemplului reparat închide abaterea concretă, fără a demonstra toate proprietățile semantice sau vizuale.

</details>

- Repară documentul, declarația sau dovada indicată de constatare.
- Păstrează controlul eșuat original și demonstrează cazul reparat.
- Reconciliază criteriul în feedback după verificările native și ale edițiilor.

[Standardul documentației](Documentation.md) deține compoziția lizibilă.
[Regulile README](../src/Atf.Governance/ReadmeRules.cs) protejează inventarele selectate;
[regulile Markdown](../src/Atf.Governance/DocumentationRules.cs) guvernează toate documentele menținute.

<details>
<summary>Catalogul regulilor și remedierea constructivă</summary>

| Regulă | Situație respinsă | Direcție de remediere |
|---|---|---|
| SDK-OWNER / PROJECT-EDGE | SDK sau dependență în responsabilul greșit | Folosește contractul UI neutru |
| NAMESPACE-PATH / TEST-SCOPE | Namespace divergent sau teste în producție | Restabilește responsabilitatea modulului/sursei |
| CODE-ENGLISH / GENERIC-NAME | Cod localizat sau identitate numerotată | Identificatori/comentarii în engleză; nume reutilizabile |
| LIBRARY-ORIGIN | Publicație fizică sau încărcată diferită | Restaurează perechea originală |
| DOC-README-SHAPE / ORIENTATION / FACTS | Orientare lipsă, ascunsă sau deplasată | Scop, graniță și verificare vizibile |
| DOC-README-STACK / ANCHOR / TABLE | Inventar deschis sau incorect | Secțiune închisă și ancore stabile |
| DOC-TECHNOLOGY | Selecție absentă/veche sau domeniu greșit | Urmează declarațiile fizice |
| DOC-DIRECTION / DIAGRAM-SIZE / LABEL / EDGE | Flux prea mare sau neexplicat | Concepte orizontale compacte și relații numite |
| DOC-LEGEND | Legendă împrumutată din altă secțiune | Legendă imediată închisă pentru diagrama respectivă |
| DOC-PROSE / PROSE-RUN | Text dens împărțit pe linii sau paragrafe repetate | Liste, tabele compacte sau diagrame explicate |
| DOC-TABLE / STYLE | Tabel incorect sau prezentare injectată | Markdown semantic și celule limitate |
| DOC-COMMAND / FENCE / DISCLOSURE | Comenzi vizibile sau blocuri incorecte | Detalii operaționale închise și blocuri tipizate |
| DOC-LINK | Trimitere absentă sau specifică stației | Legătură relativă către responsabil |
| EDITION-STRUCTURE / LANGUAGE / CODE | Secțiuni lipsă, cod diferit sau narațiune netradusă | Ierarhie, secțiuni, legături și octeți pereche |
| TEST-INVENTORY | Sursa, scriptul și numerele vizibile diferă | Reconciliază selecția executabilă |
| ARTIFACT-SNAPSHOT / RENDER-READABILITY | Snapshot schimbat sau confirmare de randare invalidă | Recalifică octeții și geometria |
| REPORT-EVIDENCE | Insignele verzi contrazic valori/acțiuni | Restabilește sensul comparațiilor și ordinea |

</details>

## Ce stabilesc verificările

| Verificare | Stabilește | Rămâne separat |
|---|---|---|
| Verificări de sursă/componentă | Responsabilități declarate, refuzuri controlate și comportament reparat | Dovada completă MSBuild/a limbajului |
| CLI pentru ediții pereche | Aceleași căi/octeți, blocuri, legături și ierarhie | Calitatea completă a traducerii naturale |
| Admiterea artefactului | Confirmări native/de randare exacte și semantica sursei păstrate | Rularea nouă a aplicației |
| Inspecția cititorului | Aranjare observată, încadrare și diagrame utile | Garanția universală de browser sau business |

Roslyn distinge referințele SDK reale de datele textuale. Verificările Markdown inspectează
paragrafe complete și ambele tipuri de delimitatori; legenda ulterioară nu validează
altă diagramă. Pragurile sursei completează revizia randării, fără a o înlocui.

<details>
<summary>Auditează edițiile reale după build-ul blocat</summary>

```powershell
dotnet run --project src/Atf.Governance -c Release --no-build -- --audit-editions <english-root> <romanian-root>
```

</details>

## Dovezile au responsabil, nu sunt presupuse

- Selecția testelor urmează adnotările, scriptul de rulare și tabelul vizibil de testare.
- Admiterea artefactului leagă HTML-ul exact, publicația originală, revizia și confirmările.
- Regulile semantice compară ruta, identitatea, finalizarea acțiunilor și ordinea reale.
- Interacțiunea secțiunilor și geometria 1440/1100 px aparțin unei confirmări separate.
