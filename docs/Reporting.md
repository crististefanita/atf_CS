# Raportare Java originală, observații auditabile

C# deține valorile observate și comparațiile de business. Publicația Java Reporting
originală deține HTML-ul Extent, redactarea datelor și interacțiunea; puntea transportă
și compune dovezile apelantului.

## Cum devine o observație dovadă?

```mermaid
flowchart LR
    UI["UI observations"] -->|compares| Checkpoint["Owned checkpoint"] -->|transports| Bridge["Java bridge"] -->|renders| HTML["Extent evidence"]
```

<details>
<summary>Legendă — observație, verdict și prezentare</summary>

UI observă o singură dată și calculează comparația înaintea transportului. Puntea mapează valorile apelantului în API-ul original de raportare. Captura oferă context; confirmarea transportului și aspectul HTML nu demonstrează independent acceptanța.

</details>

| Suprafața raportului | Semnificație | Granița acceptanței |
|---|---|---|
| SETUP | Achiziția browserului | Eșecul oprește corpul testului |
| TEST BODY | Observații și verificări de business | Patru comparații independente în exemplul păstrat |
| Actions | Mecanică finalizată înaintea unei verificări | Atașată o dată; inițial colapsată |
| Assert | Nume, așteptat, observat, rezultat | Valorile eșuate nu pot deveni PASS |
| Screenshot | PNG al întregului viewport configurat | Context, nu verdict |
| TEARDOWN | Eliberare și reconciliere terminală | Nu poate ascunde eșecul corpului |

[Adaptorul NUnit](../src/Atf.NUnit/BaseUiTest.cs) păstrează autoritatea rezultatelor native.
[IReportCase](../src/Atf.Reporting/IReportCase.cs) izolează publicarea, astfel încât eroarea
unei diagnoze sau faze să nu oprească încercarea eliberării browserului.

## Ce se întâmplă când un pas este întrerupt?

```mermaid
flowchart LR
    Mechanics["Completed mechanics"] -->|next step| Owner{"Evidence owner"}
    Owner -->|compared| Check["Expected / actual"]
    Owner -->|interrupted| Context["Failure / skip context"]
```

<details>
<summary>Legendă — contextul supraviețuiește întreruperii</summary>

Mecanicile finalizate ajung la următorul responsabil al dovezii. Comparația oferă verdictul de business; eroarea păstrează cauza originală, iar omiterea intenționată păstrează contextul fără o comparație reușită inventată. Eșecul și omiterea rămân rezultate distincte.

</details>

- ACTION conține mecanică finalizată, fără excepții sau rânduri de comparație de business.
- VALIDATION transportă valori așteptate/observate calculate independent.
- FAILURE păstrează cauza originală, mecanicile în așteptare și ținta reală.
- O acțiune finală nevalidată respinge PASS; SKIP intenționat folosește observații fără verdict.

[Regulile semantice](../src/Atf.Governance/ReportEvidenceRules.cs) verifică ruta, identitatea,
textul acțiunii și ordinea mecanicilor din catalogul păstrat. Sunt un contract specific
exemplului, nu un oracol universal de business.

## HTML lizibil și recuperabil

| Graniță | Contract păstrat | Protecție |
|---|---|---|
| Publicația originală | JAR/POM exacți și stiluri/scripturi originale | [Proveniența bibliotecii](../lib/README.md) |
| Vedere compactă | Navigator de 220 px la 993–1200 px | Profil geometric propriu; observații nemodificate |
| Previzualizare | 240 de caractere pentru comparație; valori complete păstrate | Configurația publicației și transportul tipizat |
| Artefact acceptat | extent-report.html cu PNG-uri inline complete | Rezultat nativ, inspecție de artefact și confirmare a randării |

Eliminarea profilului unic recuperează HTML-ul original și hash-ul înregistrat.
La 1440 px se păstrează aranjarea publicației; [verificările offline](../tests/Report.RenderChecks/README.md)
inspectează interacțiunea, sensul comparațiilor și geometria la 1440/1100 px.

<details>
<summary>Admiterea transportului, anularea și eliberarea</summary>

Un proces Java deservește o rulare prin JSON-lines corelate și serializate.
Pornirea verifică publicația încărcată efectiv. [Transportul](../src/Atf.Reporting/JavaReportTransport.cs)
și [puntea](../bridge/README.md) dețin aceste limite operaționale:

| Eveniment | Regulă | Consecință |
|---|---|---|
| Admiterea cererii | Cele 120 de secunde încep înaintea achiziției canalului | Anularea limitează I/O așteptat; serializarea sincronă nu este întreruptă |
| Anulare înaintea trimiterii | Nu se trimite un cadru | Canalul poate rămâne utilizabil |
| Anulare după trimitere, EOF sau confirmare coruptă | Se păstrează prima cauză terminală | Cererile noi necesită altă rulare |
| Refuz corelat de operație | Diagnoză cu responsabil primit | Operațiile valide ulterioare rămân posibile |
| Eliberare concurentă | Fiecare apelant așteaptă aceeași operație de închidere | Fără revenire înaintea finalizării responsabilului |
| Oprire | 15 secunde normal; cel mult 5 secunde pentru confirmarea opririi forțate | Oprește lucrul nou și așteaptă procesul propriu |

Argumentele relative de classpath păstrează rădăcinile Unicode relocate. Candidații se
rezolvă față de rădăcina capturată; schimbarea directorului curent nu redirecționează
inspecția. Controalele native de componentă verifică granițele prin JAR-ul real.

</details>
