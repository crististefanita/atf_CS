# Atf.Api

<a id="at-a-glance"></a>

## Pe scurt

Validează operațiile HTTP și păstrează în limite datele cererilor, răspunsurilor și observațiilor.

- **Responsabilitate:** Clientul HTTP, comparațiile JSON, jurnalul de trafic și captura pasivă.
- **Graniță:** Dependențele se opresc la Core. Adaptoarele furnizează traficul observat original.
- **Verificare:** [Verificările native](src/test/Atf.Api.Checks.csproj) resping intrările nesigure și verifică apartenența dovezilor.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului. `source` indică o referință locală.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| NUnit | 4.3.2 | `verification` — Rulează verificările native | [Declarație](src/test/Atf.Api.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările în runnerul nativ | [Declarație](src/test/Atf.Api.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește rularea și emite rezultate TRX | [Declarație](src/test/Atf.Api.Checks.csproj) |

</details>

## Flux și responsabilități

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Request"] -->|admit| B["HTTP operation"] -->|observes| C["Response"] -->|records| D["HTTP evidence"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Păstrează operația, sursa și rezultatul legate de invocarea originală.
- Dovezile HTTP alimentează o comparație declarată independent.

</details>

<details>
<summary>Referințe</summary>

- [Arhitectură](../docs/Architecture.md)
- [Strategia de testare](../docs/Testing.md)

</details>

[Testarea](../docs/Testing.md) identifică verificările de componentă.
