# Atf.Rag

<a id="at-a-glance"></a>

## Pe scurt

Regăsește fragmente originale pentru revizia locală. Fiecare citare consemnează calea, intervalul de linii și hash-ul SHA-256.

- **Responsabilitate:** Inventarul surselor publice, potrivirea lexicală și ordinea stabilă a citărilor.
- **Graniță:** Interogarea selectează fragmente publice. Setările private, legăturile simbolice și ieșirile generate sunt excluse.
- **Verificare:** [Verificările native](src/test/Atf.Rag.Checks.csproj) acoperă inventarul, termenii Unicode și citările legate de octeți.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului. `source` indică o referință locală.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| NUnit | 4.3.2 | `verification` — Rulează verificările native | [Declarație](src/test/Atf.Rag.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările în runnerul nativ | [Declarație](src/test/Atf.Rag.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește rularea și emite rezultate TRX | [Declarație](src/test/Atf.Rag.Checks.csproj) |

</details>

## Flux și responsabilități

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Public source"] -->|bounds| B["Source inventory"] -->|matches| C["Focused terms"] -->|cites| D["Exact excerpt"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Inventarul include README-ul fiecărui modul și sursele din directorul său `src`.
- Căutarea potrivește cuvinte întregi și segmente de identificatori.
- Rezultatele păstrează textul UTF-8 original și hash-ul octeților citiți.

</details>

<details>
<summary>Referințe</summary>
- [RAG și revizia dovezilor](../docs/governance/RAG.md)

- [Guvernanță](../docs/governance/Governance.md)
- [atf-governance](../atf-governance/README.md)

</details>

[Guvernanța](../docs/governance/Governance.md) stabilește ce alte dovezi sunt necesare unui verdict.

<details>
<summary><strong>Regăsește citări pentru revizia locală</strong></summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --retrieve "order evidence"
```

Comanda întoarce cel mult 12 citări și un statut consultativ.

</details>
