# Documentation best practices

An owner README is a map of a usable contract. Explain its purpose, responsibility,
boundary and verification before sending the reader to implementation details.

## First-screen contract

The root and eight production-module READMEs share this order:

1. One title, then visible **At a glance** orientation.
2. A short purpose and three concise facts: **Owns**, **Boundary**, **Verification**.
3. One closed **Technology stack — runtime, reporting and verification** disclosure.
4. A useful horizontal flow, its adjacent legend and routes to deeper owners.

Keep the verification criterion visible. Link to the module's actual checks project;
the root links to the testing strategy. Commands, version tables and exceptions are
secondary information and stay collapsed. Stable `at-a-glance` and `technology-stack`
anchors have the same spelling in both editions.

## Claims follow their owners

```mermaid
flowchart LR
    Source["Live source + declarations"] --> Claim["Scoped README claim"] --> Guard["Negative + repaired controls"] --> Review["Semantic and visual review"]
```

<details>
<summary>Legend — facts, checks and review</summary>

Arrows show the review sequence. Source establishes dependencies and behavior;
governance rejects bounded drift. Human review checks whether the account is useful,
truthful and easy to scan. A passing source check does not prove visual quality.

</details>

| Claim | Source of truth | Protection |
|---|---|---|
| Compiler selection | SDK file | Exact selected version and declaration link |
| Module dependencies | Production and checks projects | Runtime versus verification scope |
| Package selections | Central NuGet model or explicit project override | Exact selection, missing/duplicate/extra rows |
| Reporting ownership | Original publication POM and bridge | Java reporting separated from .NET transport |
| Acceptance boundary | Owned checks and testing strategy | Visible verification route; semantic review |

The root stack highlights the main technologies. Each module inventories its direct
production references, verification packages and additional checks-project owners.
It omits its own checks-to-module reference. Reporting additionally names its original
Java publication. `source` means a local project reference, not a package version.
Scopes `build`, `runtime`, `verification`, `reporting` and `documentation` are stable
technical keys; a shared dependency can have `runtime / verification` scope.

## Readable shape

- Use bullets for decisions, short tables for comparisons and diagrams for relationships.
- Give each diagram a clear question and an adjacent legend explaining arrows and limits.
- Keep purpose and acceptance outside disclosures; collapse operations and deeper detail.
- Use semantic Markdown, relative owner links and descriptive disclosure summaries.
- Keep the technology table to four columns: technology, selection, purpose and declaration.
- Limit each orientation bullet to 240 characters and each inventory cell to 160,
  including markup. Move deeper explanation to its owner instead of widening the table.
- Translate narrative and labels into Romanian; preserve paths, code blocks and technical keys.

The character bounds are conservative source checks. They cannot measure rendered
column widths, natural-language truth or every MSBuild evaluation. Review both editions
for clarity and rendered wrapping when changing layout; do not claim browser acceptance
from a Markdown or governance result.

## Constructive governance

[README rules](../src/Atf.Governance/ReadmeRules.cs) protect section order, visible
facts, stable anchors, one closed inventory, language and compact table shape.
[Technology rules](../src/Atf.Governance/TechnologyRules.cs) derive selections from
physical declarations. [Negative and repaired controls](../tests/Atf.Governance.Checks/ReadmeRulesTests.cs)
cover both languages, hidden/fenced examples and independently changed contracts.

Fix the owned document or declaration named by the finding. Its hint describes the
required shape or source. Reconcile the gap in [feedback](feedback/README.md), rerun
the checks and the [paired-edition audit](Governance.md), then close the criterion.
The [root README](../README.md) and [Core README](../src/Atf.Core/README.md) are live examples.
