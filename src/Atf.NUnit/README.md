# Atf.NUnit

Un fixture deține rularea de raportare; fiecare invocare primește browser și caz de raportare proprii. Validarea secvențială respinge suprascrierile din assembly, fixture și metode înaintea alocării. Eșecul configurării împiedică executarea corpului. Eliberarea și respingerea dovezilor pot invalida succesul nativ; skip-ul intenționat rămâne distinct.

```mermaid
flowchart LR
    Setup["Acquire invocation"] --> Body["Native NUnit body"] --> Cleanup["Release browser"] --> Verdict["Reconcile evidence verdict"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

NUnit păstrează problemele corpului și teardown-ului. Probele interne sunt executate separat, iar XML-ul lor original este inspectat.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.NUnit.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

IReportCase separă publicarea invocării de responsabilitatea browserului. Controalele native verifică erori de diagnostic și de început al fazei de eliberare peste publicația Java reală. În ambele situații runnerul respinge succesul, iar portul resursei se închide o singură dată.
