# Bune practici pentru documentație

Documentul unui responsabil explică un contract utilizabil: scop, responsabilitate,
granițe și verificare. Păstrează orientarea vizibilă și trimite la un responsabil
menținut pentru detalii.

## Compune primul ecran

- Fiecare README începe cu un singur titlu și orientarea vizibilă Pe scurt.
- Documentul principal și modulele de producție adaugă Responsabilitate, Graniță și Verificare.
- Inventarul tehnologic rămâne într-o secțiune închisă înaintea secțiunii următoare.
- Explică relațiile prin diagrame utile; fiecare are o legendă colapsată și o secțiune separată de referințe.
- Păstrează vizibile criteriile; colapsează comenzile, inventarele și justificările operaționale.

Ancorele stabile at-a-glance și technology-stack corespund între ediții.
[README-ul principal](../../README.md) și [README-ul Core](../../atf-core/README.md) sunt exemple live.

## Cum rămâne o afirmație de încredere?

- Pune profilul compact pe primul rând al fiecărei diagrame Mermaid.
- Păstrează fluxul de la stânga la dreapta, cu 3–8 concepte și etichete de 2–16 caractere.
- Folosește două până la cinci puncte în legenda închisă, până la 200 de caractere fiecare.

- Verifică textul randat în coloane late și compacte. Scurtează etichetele sau grupează etapele de execuție când textul devine prea mic.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Source + declarations"] -->|supports| Claim["Scoped claim"] -->|protects| Guard["Negative + repair"] -->|calibrates| Review["Reader review"]
```

<details>
<summary><strong>Legendă — sursă factuală și verificare limitată</strong></summary>

- Sursa stabilește dependențele și comportamentul; documentul formulează afirmația cu responsabil.
- Controalele negative și reparate protejează forma verificabilă.
- Revizia cititorului verifică sensul și utilizarea randată, pe care sursa nu le demonstrează complet.

</details>

<details>
<summary>Referințe</summary>

- [atf-governance](../../atf-governance/README.md)
- [Guvernanță](Governance.md)

</details>

| Afirmație | Sursa adevărului | Verificare |
|---|---|---|
| SDK și pachete | Fișier SDK, versiuni centrale, suprascrieri explicite | Versiune selectată exactă și declarație |
| Dependențe de modul | Proiecte de producție și verificări | Execuție separată de verificare |
| Responsabilitatea raportării | POM original și punte | Randare originală separată de transportul .NET |
| Acceptanță de business | Verificări responsabile și valori observate | Graniță explicită și rezultat nativ |

Inventarele modulelor includ referințele directe de producție, pachetele de verificare
și responsabilii suplimentari din verificări. Omit referința către propriul modul;
Reporting numește suplimentar publicația Java.

- source indică o referință locală, fără a-i atribui o versiune fictivă de pachet.
- build, runtime, verification, reporting și documentation sunt chei tehnice stabile.
- Dependența comună producției și verificărilor are domeniul runtime / verification.

## Păstrează proporția detaliilor vizuale

| Zonă | Verificare de sursă | Revizia cititorului |
|---|---|---|
| Proză | Cel mult 3 propoziții / 224 de caractere fără destinațiile linkurilor; fără 3 paragrafe dense consecutive | Decizia este mai clară prin liste sau tabel? |
| Flux | 3–8 concepte; etichete de cel mult 24 de caractere, 18 în README-ul principal | O întrebare, lizibilă dintr-o privire |
| Relații | Săgeți numite cu cel mult 16 caractere | Verbul corespunde dependenței sau fluxului real |
| Legendă | Imediat alăturată, implicit închisă | Explică săgeți, responsabili și limitele dovezii |
| Tabele | 2–4 coloane; celule de cel mult 240 de caractere | Lățimi utile echilibrate și încadrare naturală |
| Inventar responsabil | Elemente de cel mult 240; celule de cel mult 160 de caractere | Versiunile sunt secundare, scopul rămâne vizibil |

Folosește titluri, liste și tabele în Markdown semantic.

Verificările de sursă numără marcajele din celulele inventarului. Lățimea coloanelor randate și comportamentul Mermaid sau MSBuild au verificări proprii.

## Păstrează ediții engleză și română echivalente

- Tradu narațiunea, titlurile și rezumatele secțiunilor colapsate.
- Păstrează căile, blocurile de cod, diagramele, cheile tehnice și țintele legăturilor.
- Păstrează ierarhia și secțiunile, inclusiv delimitatorii tilde și cei de lungime variabilă.
- Revizuiește sensul complet în ambele ediții; paritatea structurală nu demonstrează fiecare cuvânt tradus.

## Remediază constructiv

[Regulile README](../../atf-governance/src/main/Documentation/ReadmeRules.cs), [regulile Markdown](../../atf-governance/src/main/Documentation/DocumentationRules.cs) și [puntea comună](../../atf-governance/src/main/Documentation/SharedMarkdownLinks.cs)
și [controalele negative/reparate](../../atf-governance/src/test/DocumentationLayoutTests.cs)
indică domeniul contractului, poziția sursei și direcția de remediere.

Repară documentul responsabil, reconciliază [feedback-ul](../feedback/README.md), rerulează
verificările și [auditul edițiilor](Governance.md). Închide criteriul doar după observarea
controlului negativ urmărit și a documentului reparat.

## Documentează operațiile din UI

Păstrează câte un rând pentru fiecare operație publică din `UiActions` în [catalogul UI](../../atf-ui/README.md#ui-interactions). Notează scopul și păstrează mecanica specifică în README-ul adaptorului.

`DOC-UI-OPERATIONS` semnalează metodele lipsă, duplicate sau fără corespondent în cod.

## Păstrează proza ușor de parcurs

`DOC-READING` semnalează paragrafele care depășesc 224 de caractere după eliminarea destinațiilor din linkuri.

- Folosește un tabel pentru comparații și responsabilități.
- Scrie pașii într-o listă.
- Arată fluxul într-o diagramă orizontală cu legendă.

## Harta de la intrare

Harta principală din README răspunde unei singure întrebări. Folosește maximum șase concepte și cinci etape de la stânga la dreapta.

- Grupează observațiile în diagramă și detaliază sursele în legendă.
- După diagramă, închide legenda și referințele în secțiuni separate.
- Mută inventarul detaliat în pagina responsabilă și verifică randarea în lățimea folosită de cititori.
