# Atf.Core

<a id="at-a-glance"></a>

## Pe scurt

Validează setările înaintea alocării resurselor. Păstrează configurația, valorile comparațiilor și cauzele primare independente de furnizorii de execuție.

- **Responsabilitate:** Validarea configurației, comparații imuabile și eliberarea ordonată a resurselor.
- **Graniță:** Producția nu referă SDK-uri de browser, procese de raportare sau runner de teste.
- **Verificare:** [Verificările native](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) resping setările invalide și păstrează prima cauză la eliberare.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
flowchart LR
    Input["Declared settings"] --> Admission["Validate all boundaries"] --> Snapshot["Immutable configuration"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Core.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

ReleaseAsync încearcă toate acțiunile de eliberare și păstrează prima cauză. SuppressReleaseAsync atașează erorile eliberării unei cauze deja existente. Același contract se aplică proprietarilor asincroni Playwright și serviciului sincron Selenium.

Rândurile nule din comparații sunt respinse la construirea evenimentului, înaintea publicării. Comportamentul urmează validarea listei imuabile din varianta Java.

ACTION nu poate conține o eroare. FAILURE cere cauza originală și nu poate conține rânduri de comparație. Ambele granițe runtime impun același contract de admitere.

Vezi [standardul documentației](../../docs/Documentation.md).
