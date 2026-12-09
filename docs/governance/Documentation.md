# Documentation best practices

An owner document explains a usable contract: purpose, responsibility, boundaries and
verification. Keep orientation visible, and link to one maintained owner for deeper detail.

## Compose the first screen

- Each owner README starts with one title and visible At a glance orientation.
- Root and production modules add concise Owns, Boundary and Verification facts.
- Their technology inventory stays in one closed disclosure before the next section.
- Explain relationships with useful diagrams; follow each with its own closed legend and a separate source disclosure.
- Keep acceptance criteria visible; collapse commands, version inventories and operational rationale.

Stable at-a-glance and technology-stack anchors match between editions.
The [root README](../../README.md) and [Core README](../../atf-core/README.md) are live examples.

## How does a claim stay trustworthy?

- Use the compact init as the first line of every Mermaid flowchart.
- Keep the flow left to right with 3–8 concepts and relationship labels of 2–16 characters.
- Use two to five direct bullets in the closed legend, up to 200 characters each.

- Check the rendered text in wide and compact document columns. Shorten labels or group runtime steps when the diagram scales them down.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Source + declarations"] -->|supports| Claim["Scoped claim"] -->|protects| Guard["Negative + repair"] -->|calibrates| Review["Reader review"]
```

<details>
<summary><strong>Legend — factual source and bounded verification</strong></summary>

- Source establishes dependencies and behavior; the document states the owned claim.
- Negative and repaired controls protect its verifiable form.
- Reader review checks meaning and rendered usability, which a source gate cannot prove completely.

</details>

<details>
<summary>References</summary>

- [atf-governance](../../atf-governance/README.md)
- [Governance](Governance.md)

</details>

| Claim | Source of truth | Verification |
|---|---|---|
| SDK and packages | SDK file, central versions, explicit overrides | Exact selected version and declaration |
| Module dependencies | Production and checks projects | Runtime versus verification scope |
| Reporting ownership | Original publication POM and bridge | Original rendering separated from .NET transport |
| Business acceptance | Owned checks and observed values | Explicit proof boundary and native outcome |

Module inventories include direct production references, verification packages and
additional checks-project owners. They omit the checks-to-own-module edge; Reporting
also names its Java publication.

- source denotes a local project reference, without pretending it has a package version.
- build, runtime, verification, reporting and documentation are stable technical scope keys.
- A dependency used in production and checks has runtime / verification scope.

## Keep visual detail proportional

| Area | Source guard | Reader review |
|---|---|---|
| Prose | At most 3 sentences / 224 characters without link destinations; no 3 consecutive dense paragraphs | Is the decision easier as bullets or a table? |
| Flowchart | 3–8 concepts; labels at most 24 characters, 18 in root README | One question, readable at a glance |
| Relationships | Named arrow labels at most 16 characters | Verb matches the real dependency or flow |
| Legend | Immediately adjacent, closed by default | Explain arrows, owners and proof limits |
| Tables | 2–4 columns; cells at most 240 characters | Balanced useful widths and natural wrapping |
| Owner inventory | Bullets at most 240; cells at most 160 characters | Keep versions secondary and purpose visible |

Use headings, lists and tables in semantic Markdown.

The source checks count markup in inventory cells. Rendered column widths and Mermaid or MSBuild behavior need their own checks.

## Preserve equivalent English and Romanian editions

- Translate narrative, headings and disclosure summaries.
- Preserve paths, code blocks, diagrams, technical keys and link targets.
- Preserve heading hierarchy and disclosure structure, including tilde and variable-length fences.
- Review complete meaning in both editions; structural parity does not prove every translated word.

## Repair constructively

[README rules](../../atf-governance/src/main/Documentation/ReadmeRules.cs), [Markdown rules](../../atf-governance/src/main/Documentation/DocumentationRules.cs) and the [shared bridge](../../atf-governance/src/main/Documentation/SharedMarkdownLinks.cs)
and [negative/repaired controls](../../atf-governance/src/test/DocumentationLayoutTests.cs)
name the bounded contract, source position and repair direction.

Fix the owned document first, reconcile [feedback](../feedback/README.md), rerun checks
and the [paired-edition audit](Governance.md). Close a criterion only after its intended
negative control and repaired document have both been observed.

## Document the UI operations

Keep one row per public page operation on `UiActions` in the [UI catalog](../../atf-ui/README.md#ui-interactions). Explain the purpose and keep provider mechanics in the adapter README.

`DOC-UI-OPERATIONS` flags missing, duplicate or unsupported method entries.

## Keep prose easy to scan

`DOC-READING` flags paragraphs above 224 characters after excluding link destinations.

- Use a table for comparisons and ownership.
- Put steps in a list.
- Show a flow in a horizontal diagram with a legend.

## The opening diagram

The opening README map answers one question. It uses at most six concepts and five left-to-right stages.

- Group observations on the diagram and explain their sources in the legend.
- Place the legend and references in separate closed sections after the diagram.
- Route the full inventory to its owner and review the render at the width readers use.
