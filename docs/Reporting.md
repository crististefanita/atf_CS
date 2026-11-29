# Raportare Java originală, observații .NET auditabile

Consumatorul calculează comparațiile de business și păstrează valorile complete
așteptate și observate. JAR-ul Java fixat deține HTML-ul dovezilor, stilurile originale,
interacțiunea și redactarea. Un profil CSS explicit al consumatorului ajustează geometria compactă; C# nu are un renderer Extent paralel. [Proveniența](../lib/README.md) fixează octeții.

```mermaid
flowchart LR
    Actions["Completed mechanics"] --> Checkpoint["Next UI checkpoint"]
    Observation["Captured state"] --> Comparison["Independent expected / actual"]
    Comparison --> Checkpoint
    Checkpoint --> Transport["Strict JSON-lines"]
    Transport --> Java["Original Java Reporting"]
    Java --> HTML["Extent + artifact inspection"]
```

<details>
<summary>Legendă — responsabilitatea comparației și prezentării</summary>

Mecanica se atașează o singură dată următoarei validări și apoi se golește. Verdictele comparațiilor provin din observațiile C#. Adaptorul Java le transformă în valori ale API-ului publicat și definește inventarul fazelor folosit de inspectorul original.

</details>

## Citirea raportului

| Suprafață | Semnificație | Graniță de acceptanță |
|---|---|---|
| SETUP | Alocarea browserului | Eșecul împiedică executarea corpului |
| TEST BODY | Operații și puncte de control business | Patru comparații independente în exemplul păstrat |
| Actions | Mecanică finalizată înaintea acestui punct | Colapsată; atașată o singură dată |
| Assert | Nume, așteptat, observat și rezultat | O comparație eșuată nu devine PASS |
| Screenshot | PNG complet al viewportului configurat | Context, nu verdict independent |
| TEARDOWN | Eliberarea resurselor | Eșecul nu poate ascunde rezultatul corpului |

Previzualizarea publicată de 240 de caractere rămâne neschimbată. Valorile neutre
C# și transportul păstrează textul complet. Cronometrarea fazelor Java include
publicarea între procese; durata fiecărei acțiuni este observată în C#. Nu pretindem
timpi identici între versiunea C# și framework-ul Java sursă.

## Transport și responsabilitatea erorilor

Un proces Java propriu deservește o rulare de raportare. Identificatorii versionați,
operațiile serializate și confirmările protejează ordinea. Pornirea verifică hash-ul
publicației încărcate efectiv față de manifestul original. Fiecare cerere are termen
de 120 de secunde; eliberarea închide stdin și limitează așteptarea procesului.

Operațiile incorecte și apelurile în ordine greșită sunt respinse. Lipsa comparațiilor,
invocările neîncheiate și eșecul exclusiv de cleanup resping succesul. Eșecul transportului
respinge invocarea nativă. Pașii UI nu inventează dovezi HTTP.

Argumentele classpath-ului JVM sunt relative la directorul de lucru capturat. Căile complete și valorile Unicode circulă prin JSON UTF-8; controlul de componentă pornește publicația dintr-o rădăcină relocată cu Unicode.

IReportCase este granița de publicare consumată de adaptorul NUnit. Eșecul acesteia este păstrat fără să împiedice eliberarea browserului. Controalele de componentă decorează raportarea Java reală pentru a refuza un diagnostic sau începutul fazei de eliberare; nu introduc un renderer alternativ.

## Integritatea sesiunii între procese

Bugetul implicit de 120 de secunde începe înaintea așteptării pentru canal și acoperă admiterea și I/O. Anularea înaintea trimiterii nu consumă un mesaj. Anularea după trimitere, EOF sau o confirmare incorectă marchează sesiunea ca eșuată; o invocare ulterioară primește cauza inițială și necesită o rulare nouă. O respingere corelată a unei operații rămâne recuperabilă.

Închiderea blochează cererile noi și anulează I/O în curs. Apelurile concurente așteaptă aceeași eliberare. Procesul propriu are 15 secunde pentru oprire, apoi maximum 5 secunde pentru confirmarea opririi forțate. Aceste bugete vizează admiterea și I/O, nu timpul CPU al serializării.

[Contractul ReadLineAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader.readlineasync?view=net-10.0) permite pierderea datelor parțiale la anulare; canalul nu este reutilizat după o cerere trimisă și întreruptă. [Oprirea procesului](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.kill?view=net-10.0) este confirmată explicit, deoarece Kill este asincron.

## Rapoarte compacte și inspecție

Fișierul rezultat se numește extent-report.html. La 993–1200 px, profilul
consumatorului rezervă 220 px navigatorului și oferă restul spațiului dovezilor.
Fonturile, culorile, scripturile, observațiile și verdictele originale rămân neschimbate.
La 1440 px se păstrează aspectul publicației. Profilul este inclus o singură dată înaintea inspecției artefactului.

| Graniță | Dovadă | Răspuns la eroare |
|---|---|---|
| HTML publicat | Octeții originali se recuperează eliminând profilul unic; SHA-256 păstrat | Respingem orice altă modificare |
| Geometrie compactă | Navigator vizibil, fără depășiri de tabele sau celule tăiate | RENDER-READABILITY cu recomandare de remediere |
| Responsabilitate business | Trei acțiuni, doi proprietari ai etapelor, patru comparații explicite | Respingem dovezi lipsă, reordonate sau promovate |
| Căi de inspecție | Relative la rădăcina proiectului capturată | Schimbarea directorului curent nu redirecționează auditul |
| Eliberare concurentă | Toți apelanții așteaptă aceeași finalizare | Păstrăm eroarea originală de închidere |

[Verificările de randare offline](../tests/Report.RenderChecks/README.md) deschid
HTML-ul real la 1440 și 1100 px, verifică extinderile și salvează fiecare comparație.
Nu navighează la aplicația testată. Capturile susțin revizia; rezultatele native și
valorile așteptate/observate independente rămân decisive.

## Pașii întrerupți își păstrează dovezile

Mecanicile finalizate se atașează o singură dată comparației următoare. Dacă observația
eșuează, aceleași mecanici însoțesc cauza originală. Dacă începe cleanup-ul înaintea
unei comparații ulterioare, invocarea nu poate raporta PASS. Un SKIP intenționat
păstrează mecanicile fără să inventeze un verdict business.
Mecanicile sărite folosesc observațiile fără verdict ale rendererului original;
nu sunt reprezentate drept aserțiuni business.

```mermaid
flowchart LR
    Mechanics["Completed mechanics"] --> Next{"Next evidence owner"}
    Next -->|comparison| Check["Expected / actual + PNG"]
    Next -->|failure| Cause["Original cause + mechanics"]
    Next -->|intentional skip| Skip["Mechanics retained · no business PASS"]
```

<details>
<summary>Legendă — finalizarea este separată de acceptanță</summary>

Săgețile atribuie următorul proprietar al dovezii. Mecanicile finalizate rămân observații tehnice; numai o comparație independentă între așteptări și observații oferă acceptanță business. Eroarea și saltul păstrează contextul fără să fabrice o comparație reușită.

</details>

| Dovadă | Semnificație necesară | Respingere |
|---|---|---|
| ACTION | Mecanism finalizat, fără excepție sau rânduri de comparație | Respingem admiterea contradictorie |
| VALIDATION | Rânduri independente cu așteptări și observații | Insigna nu înlocuiește valoarea observată |
| FAILURE | Cauză originală, fără comparații business | Păstrăm mecanicile în așteptare și ținta reală |
| Observarea URL-ului | Aceeași graniță de eroare ca pentru text | Publicăm o singură dată și păstrăm cauza primară |

REPORT-EVIDENCE verifică valorile reale ale catalogului păstrat, ruta, identitatea
selectată, textul cumpărării și câmpurile ordonate ale mecanicilor. Completează
geometria; este contractul exemplului din sursă, nu un oracol universal de produs.
