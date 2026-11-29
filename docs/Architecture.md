# Arhitectură și responsabilități

Core conține valori imuabile. UI definește contractul motorului; fiecare furnizor
deține SDK-ul browserului. Paginile aplicației importă doar UI neutru. NUnit compune
invocarea, iar Reporting transportă dovezile către publicația Java originală.

```mermaid
flowchart LR
    Config["Validate captured settings"] --> Report["Start Java evidence session"]
    Report --> Browser["Acquire selected browser"]
    Browser --> Body["Run shared NUnit body"]
    Body --> Cleanup["Release invocation resources"]
    Cleanup --> Verdict["Reconcile native + evidence outcome"]
    Verdict --> Inspect["Close and inspect original HTML"]
```

<details>
<summary>Legendă — ciclu de viață, nu dependențe de compilare</summary>

Săgețile arată ordinea execuției. Configurația invalidă și paralelismul suprascris sunt respinse înaintea alocării. Eșecul configurării împiedică executarea corpului; resursele deja alocate sunt eliberate. Închiderea raportului inspectează inventarul definit de consumator.

</details>

## Direcția dependențelor

| Responsabil | Dependențe de producție | Graniță |
|---|---|---|
| Core | Biblioteca de bază .NET | Fără browser sau runner de teste |
| UI | Core | Mecanică asincronă neutră |
| Playwright / Selenium | Core, UI și SDK propriu | Implementările browserului |
| Reporting | Core | Graniță între procese; fără UI sau NUnit |
| NUnit | Core, UI, Reporting și NUnit | Ciclul invocării |
| Tests | UI | Pagini; runnerul și furnizorii aparțin verificărilor |
| Governance | Core și Roslyn | Inspecția codului și documentelor |

Puntea se compilează separat în Java și nu creează un ciclu de dependențe .NET.
Conține doar transport și compoziția consumatorului. Publicația originală deține
randarea, resursele, redactarea și contractele artefactelor. Un profil CSS explicit
al consumatorului ajustează geometria compactă fără să rescrie dovezile publicate. Codul Java nu execută UI-ul aplicației.

## Eliberarea independentă de publicare

Fiecare încercare de publicare este izolată. Un diagnostic, o fază sau un rezultat de raportare eșuat nu poate împiedica încercarea de eliberare a browserului. IReportCase delimitează publicarea invocării; implementarea implicită folosește aceeași publicație Java. NUnit păstrează eșecul corpului și adaugă problemele din teardown.

Transportul este serializat atât pentru cereri, cât și pentru eliberare. O confirmare coruptă nu devine o nouă observație business; sesiunea păstrează prima eroare terminală. Respingerea unei operații cu identificator corect nu este confundată cu pierderea canalului.
