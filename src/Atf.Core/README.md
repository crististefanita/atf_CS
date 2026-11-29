# Atf.Core

Capturează configurația înaintea alocării resurselor. Construcția directă și încărcarea fișierului împart validarea URL-ului, duratei, viewportului și căilor. Comparațiile păstrează valorile complete; eliberarea închide fiecare resursă și reține cauza inițială.

```mermaid
flowchart LR
    Input["Declared settings"] --> Admission["Validate all boundaries"] --> Snapshot["Immutable configuration"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Aici nu apar SDK-uri de browser, procese de raportare sau runnere de teste.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Core.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

ReleaseAsync încearcă toate acțiunile de eliberare și păstrează prima cauză. SuppressReleaseAsync atașează erorile eliberării unei cauze deja existente. Același contract se aplică proprietarilor asincroni Playwright și serviciului sincron Selenium.

Rândurile nule din comparații sunt respinse la construirea evenimentului, înaintea publicării. Comportamentul urmează validarea listei imuabile din varianta Java.

ACTION nu poate conține o eroare. FAILURE cere cauza originală și nu poate conține rânduri de comparație. Ambele granițe runtime impun același contract de admitere.
