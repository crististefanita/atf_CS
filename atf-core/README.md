# Atf.Core

<a id="at-a-glance"></a>

## Pe scurt

Validează setările înaintea alocării resurselor. Păstrează configurația, valorile comparațiilor și cauzele primare independente de furnizorii de execuție.

- **Responsabilitate:** Validarea configurației, comparații imuabile și eliberarea ordonată a resurselor.
- **Graniță:** Producția nu referă SDK-uri de browser, procese de raportare sau runner de teste.
- **Verificare:** [Verificările native](src/test/Atf.Core.Checks.csproj) resping setările invalide și păstrează prima cauză la eliberare.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.Core.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.Core.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.Core.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Input["Declared settings"] -->|validates| Admission["Admission"] -->|captures| Snapshot["Immutable values"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Admiterea validează setările înaintea construirii valorilor imuabile.
- Consumatorii alocă resursele. Core păstrează comparațiile și cauzele primare.

</details>

<details>
<summary>Referințe</summary>

- [Configurare](../docs/Configuration.md)
- [Arhitectură](../docs/Architecture.md)

</details>

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.Core.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.Core.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

## Păstrarea cauzelor și validarea dovezii

- ReleaseAsync încearcă toate eliberările și păstrează prima cauză; SuppressReleaseAsync atașează erorile la cauza existentă.
- Rândurile nule de comparație sunt respinse înaintea publicării, la construirea evenimentului de audit.
- ACTION nu transportă o excepție; FAILURE cere cauza originală și nu conține rânduri de comparație de business.

Vezi [standardul documentației](../docs/governance/Documentation.md).
