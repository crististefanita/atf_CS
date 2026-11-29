# Bune practici pentru documentație

README-ul unui responsabil este harta unui contract utilizabil. Explică scopul,
responsabilitatea, granița și verificarea înaintea detaliilor de implementare.

## Contractul primului ecran

README-ul principal și cele opt README-uri ale modulelor de producție păstrează ordinea:

1. Un singur titlu, apoi orientarea vizibilă **Pe scurt**.
2. Un scop concis și trei informații: **Responsabilitate**, **Graniță**, **Verificare**.
3. O singură secțiune închisă **Tehnologii — execuție, raportare și verificare**.
4. Un flux orizontal util, legenda imediată și trimiteri către responsabilii detaliilor.

Păstrează vizibil criteriul de verificare. Leagă proiectul real de verificări al modulului;
documentul principal trimite la strategia de testare. Comenzile, tabelele de versiuni și
excepțiile sunt informații secundare și rămân colapsate. Ancorele `at-a-glance` și
`technology-stack` au aceeași scriere în ambele ediții.

## Afirmațiile urmează responsabilul

```mermaid
flowchart LR
    Source["Live source + declarations"] --> Claim["Scoped README claim"] --> Guard["Negative + repaired controls"] --> Review["Semantic and visual review"]
```

<details>
<summary>Legendă — fapte, verificări și revizie</summary>

Săgețile arată succesiunea reviziei. Sursa stabilește dependențele și comportamentul;
guvernanța respinge abateri delimitate. Revizia umană verifică utilitatea, corectitudinea
și lizibilitatea explicațiilor. Succesul verificării sursei nu demonstrează calitatea vizuală.

</details>

| Afirmație | Sursa adevărului | Protecție |
|---|---|---|
| Selecția compilatorului | Fișierul SDK | Versiunea selectată exactă și legătura declarației |
| Dependențele modulului | Proiectele de producție și verificări | Execuție separată de verificare |
| Selecția pachetelor | Modelul NuGet central sau suprascrierea explicită | Selecție exactă, rânduri lipsă/duplicate/suplimentare |
| Responsabilitatea raportării | POM-ul publicației originale și puntea | Raportarea Java separată de transportul .NET |
| Granița acceptanței | Verificările responsabile și strategia | Trimitere vizibilă către verificări; revizie semantică |

Inventarul principal evidențiază tehnologiile esențiale. Fiecare modul inventariază
referințele directe de producție, pachetele de verificare și responsabilii suplimentari
din proiectul de verificări. Omite referința verificărilor către propriul modul.
Reporting numește suplimentar publicația Java originală. `source` indică o referință
locală de proiect, nu o versiune de pachet. Domeniile `build`, `runtime`, `verification`,
`reporting` și `documentation` sunt chei tehnice stabile; o dependență comună poate
avea domeniul `runtime / verification`.

## Structură lizibilă

- Folosește liste pentru decizii, tabele scurte pentru comparații și diagrame pentru relații.
- Fiecare diagramă răspunde unei întrebări și are imediat o legendă cu săgeți și limite.
- Scopul și acceptanța rămân vizibile; operațiile și detaliile sunt colapsate.
- Folosește Markdown semantic, legături relative și rezumate descriptive pentru secțiuni.
- Tabelul tehnologic are patru coloane: tehnologie, selecție, rol și declarație.
- Limitează fiecare element de orientare la 240 de caractere și fiecare celulă la 160,
  inclusiv marcajele. Mută explicația profundă la responsabil, fără lărgirea tabelului.
- Tradu narațiunea și etichetele în română; păstrează căile, blocurile de cod și cheile tehnice.

Limitele de caractere sunt verificări conservatoare ale sursei. Nu măsoară lățimile
randate, adevărul narațiunii sau toate evaluările MSBuild. Revizuiește claritatea și
încadrarea textului în ambele ediții când schimbi aranjarea; succesul Markdown sau al
guvernanței nu reprezintă acceptanță în browser.

## Guvernanță constructivă

[Regulile README](../src/Atf.Governance/ReadmeRules.cs) protejează ordinea secțiunilor,
informațiile vizibile, ancorele stabile, inventarul unic închis, limba și tabelul compact.
[Regulile tehnologiilor](../src/Atf.Governance/TechnologyRules.cs) derivă selecțiile din
declarațiile fizice. [Controalele negative și reparate](../tests/Atf.Governance.Checks/ReadmeRulesTests.cs)
acoperă ambele limbi, exemplele ascunse/în blocuri și contracte modificate independent.

Repară documentul sau declarația indicată de constatare. Indicația descrie structura
sau sursa necesară. Reconciliază abaterea în [feedback](feedback/README.md), rerulează
verificările și [auditul edițiilor pereche](Governance.md), apoi închide criteriul.
[README-ul principal](../README.md) și [README-ul Core](../src/Atf.Core/README.md) sunt exemple live.
