# Atf.Governance

<a id="at-a-glance"></a>

## Pe scurt

Inspectează sursa live, declarațiile proiectelor, documentația și dovezile publicației. Constatările indică responsabilul contractului și direcția de remediere.

- **Responsabilitate:** Analiza granițelor prin Roslyn, contractele documentelor, inventarele și auditul edițiilor pereche.
- **Graniță:** Verificările statice limitate completează revizia semantică și inspecția vizuală a rapoartelor.
- **Verificare:** [Verificările native](src/test/Atf.Governance.Checks.csproj) resping defecte independente cu indicații de remediere și acceptă exemplele reparate.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Rag | source | `runtime` — Regăsește citări exacte pentru revizia locală | [Declarație](../atf-rag/src/main/Atf.Rag.csproj) |
| Atf.UI | source | `verification` — Compilează exemplele documentate cu API-ul UI | [Declarație](src/test/Atf.Governance.Checks.csproj) |
| Microsoft.CodeAnalysis.CSharp | 4.13.0 | `runtime` — Parsează declarațiile C# pentru verificarea granițelor | [Declarație](src/main/Atf.Governance.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.Governance.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.Governance.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.Governance.Checks.csproj) |
| Java | 21 | `verification` — Rulează puntea Java selectată | [Declarație](bridge/pom.xml) |
| Governance Kit | 1.0.0-g19 | `verification` — Validează rutele Markdown și modificările testelor | [Declarație](../lib/governance-provenance.json) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Source + documents"] -->|inspect| Rules["Owned rules"] -->|explain| Findings["Repair hints"] -->|retest| Repair["Restored contract"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Regulile leagă dovezile din sursă de constatări și remedieri.
- Reverifică contractul reparat pentru a elimina constatarea. Revizia semantică și vizuală are criterii proprii.

</details>

<details>
<summary>Referințe</summary>

- [Guvernanță](../docs/governance/Governance.md)
- [Politica documentației](../docs/governance/Documentation.md)

</details>

Aceste verificări limitate completează revizia semantică și vizuală; nu demonstrează complet limba sau sensul diagramelor.

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.Governance.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.Governance.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

Inventarul testelor vizibil în documentație este verificat față de sursă și script. Calificarea globală a numelor și numele identice de proiecte externe nu trebuie să poată ocoli responsabilitățile.

Fiecare refuz include o direcție de remediere.

Vezi [standardul documentației](../docs/governance/Documentation.md) și [registrul de modificări ale testelor](../docs/governance/ATF_Test_Changes_Baseline.md).

Rezultatul TRX original se păstrează în [artefactele de testare](../artifacts/README.md). Auditul edițiilor folosește biblioteca pentru limbă, structură și identitatea diagramelor.
