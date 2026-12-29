# Raportare Java originală, observații auditabile

C# deține valorile observate și comparațiile de business. Publicația Java Reporting
originală deține HTML-ul Extent, redactarea datelor și interacțiunea; puntea transportă
și compune dovezile apelantului.

## Cum devine o observație dovadă?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    UI["UI observations"] -->|compares| Checkpoint["Owned checkpoint"] -->|transports| Bridge["Java bridge"] -->|renders| HTML["Extent evidence"]
```

<details>
<summary><strong>Legendă — observație, verdict și prezentare</strong></summary>

- UI observă o singură dată și calculează comparația înaintea transportului.
- Puntea mapează valorile apelantului în API-ul original de raportare.
- Captura oferă context; confirmarea transportului și aspectul HTML nu demonstrează independent acceptanța.

</details>

<details>
<summary>Referințe</summary>

- [atf-reporting](../atf-reporting/README.md)
- [Arhitectură](Architecture.md)

</details>

| Suprafața raportului | Semnificație | Granița acceptanței |
|---|---|---|
| SETUP | Achiziția browserului | Eșecul oprește corpul testului |
| TEST BODY | Observații și verificări de business | Valori așteptate și observate independente pentru fiecare caz |
| Actions | Mecanică finalizată înaintea unei verificări | Atașată o dată; inițial colapsată |
| Assert | Nume, așteptat, observat, rezultat | Valorile eșuate nu pot deveni PASS |
| Dovezi API | Operație, metodă, stare, durată și corpuri HTTP limitate | Aparțin invocării originale și au comparații proprii |
| Screenshot | PNG al întregului viewport configurat | Context, nu verdict |
| TEARDOWN | Eliberare și reconciliere terminală | Nu poate ascunde eșecul corpului |

[Adaptorul NUnit](../atf-nunit/src/main/BaseUiTest.cs) păstrează autoritatea rezultatelor native.
[IReportCase](../atf-reporting/src/main/IReportCase.cs) izolează publicarea, astfel încât eroarea
unei diagnoze sau faze să nu oprească încercarea eliberării browserului.

## Ce se întâmplă când un pas este întrerupt?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Mechanics["Completed mechanics"] -->|next step| Owner{"Evidence owner"}
    Owner -->|compared| Check["Expected / actual"]
    Owner -->|interrupted| Context["Failure / skip context"]
```

<details>
<summary><strong>Legendă — contextul supraviețuiește întreruperii</strong></summary>

- Mecanicile finalizate ajung la următorul responsabil al dovezii.
- Comparația oferă verdictul de business; eroarea păstrează cauza originală, iar omiterea intenționată păstrează contextul fără o comparație reușită inventată.
- Eșecul și omiterea rămân rezultate distincte.

</details>

<details>
<summary>Referințe</summary>

- [atf-ui](../atf-ui/README.md)
- [atf-nunit](../atf-nunit/README.md)

</details>

- ACTION conține mecanică finalizată, fără excepții sau rânduri de comparație de business.
- VALIDATION transportă valori așteptate/observate calculate independent.
- FAILURE păstrează cauza originală, mecanicile în așteptare și ținta reală.
- O acțiune finală nevalidată respinge PASS; SKIP intenționat folosește observații fără verdict.

[Regulile semantice](../atf-governance/src/main/Evidence/ReportEvidenceRules.cs) verifică instantaneul istoric de catalog
față de contractul său publicat. Verifică fiecare scenariu curent prin observațiile sale denumite.

## HTML lizibil și recuperabil

| Graniță | Contract păstrat | Protecție |
|---|---|---|
| Publicația originală | JAR/POM exacți și stiluri/scripturi originale | [Proveniența bibliotecii](../lib/README.md) |
| Vedere compactă | Aranjarea furnizată de JAR-ul Reporting selectat | HTML-ul curent și hash-ul publicației |
| Previzualizare | 240 de caractere pentru comparație; valori complete păstrate | Configurația publicației și transportul tipizat |
| Artefact acceptat | extent-report.html cu PNG-uri inline complete | Rezultat nativ, inspecție de artefact și confirmare a randării |

- Rulările curente păstrează HTML-ul original și un JSON de audit indexat după metodă.
- Shop publică un raport Extent pentru fiecare selecție NUnit și motor. Extent grupează cazurile pe clase de test, iar TRX păstrează verdictul fiecărui caz. [Responsabilitatea sesiunii NUnit](../atf-nunit/README.md#at-a-glance)
- [Verificările offline](../atf-reporting/src/test/Report.RenderChecks/README.md) inspectează sensul, interacțiunea și geometria.
- Catalogul istoric păstrează profilul compact și confirmările de execuție și randare.

<details>
<summary><strong>Admiterea transportului, anularea și eliberarea</strong></summary>

Un proces Java deservește o rulare prin JSON-lines corelate și serializate.
Pornirea verifică publicația încărcată efectiv. [Transportul](../atf-reporting/src/main/JavaReportTransport.cs)
și [puntea](../atf-reporting/bridge/README.md) dețin aceste limite operaționale:

| Eveniment | Regulă | Consecință |
|---|---|---|
| Admiterea cererii | Cele 120 de secunde încep înaintea achiziției canalului | Anularea limitează I/O așteptat; serializarea sincronă nu este întreruptă |
| Anulare înaintea trimiterii | Nu se trimite un cadru | Canalul poate rămâne utilizabil |
| Anulare după trimitere, EOF sau confirmare coruptă | Se păstrează prima cauză terminală | Cererile noi necesită altă rulare |
| Refuz corelat de operație | Diagnoză cu responsabil primit | Operațiile valide ulterioare rămân posibile |
| Eliberare concurentă | Fiecare apelant așteaptă aceeași operație de închidere | Fără revenire înaintea finalizării responsabilului |
| Oprire | 15 secunde normal; cel mult 5 secunde pentru confirmarea opririi forțate | Oprește lucrul nou și așteaptă procesul propriu |

Argumentele relative de classpath păstrează rădăcinile Unicode relocate. Candidații se rezolvă față de rădăcina capturată; schimbarea directorului curent nu redirecționează inspecția.

Controalele native de componentă verifică granițele prin JAR-ul real.

</details>

## Admiterea rulării Shop

Pentru un raport mixt UI/API, puntea confruntă valorile, verdictele și capturile Extent cu auditul sursă, la fiecare checkpoint. [Probele de componentă](../atf-reporting/src/test/ReportAdapterTests.cs)

Auditul păstrează identitatea sesiunii și SHA-256 pentru HTML-ul original. Fiecare caz NUnit scrie aceeași identitate în TRX.

Verificarea refuză un TRX din altă sesiune și un nume de produs contradictoriu chiar dacă verdictul publicat indică trecerea.

Cu `-IncludeUi`, runnerul identifică raportul direct din TRX și verifică auditul înainte să salveze acceptanța și câmpul `reportRunId` în `execution.json`.

Pentru paritatea motoarelor, compară selecțiile admise prin `--compare-runs`.

Rulează ambii furnizori Shop pe aceeași sursă din commit și același runtime compilat. Capturează intrările buildului o singură dată și folosește același inventar la admiterea fiecărui TRX și raport original.

| Etapă | Dovada sursei |
|---|---|
| Înainte și după build | `test.ps1 -IncludeUi` verifică sursele din commit și consemnează DLL-urile, manifestul dependențelor și puntea de raportare. [Profilul de sursă](../config/execution-owners.json) |
| Rezultat nativ | Fiecare rezultat NUnit poartă SHA-256 pentru inventarul de dinaintea rulării. |
| Admitere | `source-inputs.json` și `source-receipt.json` leagă inventarul de TRX, HTML, audit și măsurători. |

Adaugă `--current-source` la `--verify-run` sau `--compare-runs` pentru reverificarea inventarului cu GovernanceKit. Comenzile originale verifică și rapoartele istorice.

`--catalog <cohort-directory>` verifică manifestul unui lot Shop păstrat. Controlul leagă TRX-ul, auditul și HTML-ul original de sursa și identitatea rulării pe fiecare motor.

### Toolshop izolat

Pentru Toolshop izolat, setează `ATF_APP_BASE_URL`, `ATF_SHOP_API_URL` și `ATF_SHOP_ACCOUNT_FILE`. Folosește câte un fișier `config/*.local.properties` pentru contul fiecărei rulări.

Pentru a verifica sursa unei rulări arhivate, folosește commitul producător din manifest și reconstruiește artefactele de execuție declarate. Păstrează raportul sub identificatorul de rulare consemnat.

### Dovezile Shop publicate

Suita NUnit de guvernanță admite cohorta Shop publicată. Verifică inventarul complet, amprentele SHA-256, revizia producătoare, ciclul de viață și concordanța dintre TRX și Extent.

O invocare cu eliberare amânată a browserului produce un eșec nativ dacă testul a trecut sau a fost omis.

[Selecții de testare](testing/ATF_TestingStrategy.md#module-test-matrix) · [Catalog istoric](../artifacts/reports/README.md).
