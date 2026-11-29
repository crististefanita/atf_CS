# Constructive governance

Every finding names its owner and a repair hint. Negative controls must fail for
the intended defect; a repaired example must pass. Source checks use Roslyn syntax,
so SDK names inside localized product literals are not treated as imports.

| Rule | Rejected condition | Repair direction |
|---|---|---|
| SDK-OWNER / PROJECT-EDGE | Provider SDK or dependency in the wrong owner | Use the neutral UI contract |
| NAMESPACE-PATH / TEST-SCOPE | Namespace drift or executable tests in production | Restore module/source ownership |
| CODE-ENGLISH | Localized identifiers or comments | English code; localized literals remain data |
| LIBRARY-ORIGIN | Physical or loaded publication differs | Restore the original published pair |
| DOC-TECHNOLOGY | Missing/stale version or wrong owner | Follow the actual SDK, central versions and POM |
| DOC-README-ORIENTATION / FACTS | Missing, hidden, duplicated or late orientation | First visible At a glance; concise ownership, boundary and verification |
| DOC-README-STACK / ANCHOR / TABLE | Open, misplaced or malformed technology inventory | One closed named disclosure, stable anchors and compact four-column table |
| DOC-DIRECTION / DOC-LEGEND | Vertical flow or borrowed legend | Horizontal useful flow and its own legend |
| DOC-DIAGRAM-SIZE | One/two-node understanding diagram | Use three useful nodes or concise prose/table |
| DOC-COMMAND / DOC-FENCE | Visible recipe or unclosed code fence | Closed operational disclosure and valid fences |
| DOC-LINK / DOC-PROSE | Missing/absolute link or dense prose | Relative owner links and readable structure |
| EDITION-LANGUAGE / EDITION-CODE | Untranslated narrative or executable drift | Translate Markdown, preserve shared bytes |

These controls are bounded source inspections, not full proof of natural language,
Mermaid meaning or all MSBuild evaluations. Visual report inspection and semantic
review remain distinct acceptance steps.

The [documentation standard](Documentation.md) owns first-screen composition for the
root and eight production-module READMEs. Physical production/checks projects determine
each module's selected technologies and scopes. Both native governance and the actual
edition CLI inspect these owner documents; language-specific labels cannot be replaced
by an English disclosure in the Romanian edition.

<details>
<summary>Audit the actual paired editions</summary>

```powershell
dotnet run --project src/Atf.Governance -c Release --no-build -- --audit-editions <english-root> <romanian-root>
```

</details>

## Verifiable inventory and ownership

TEST-INVENTORY binds the visible Testing.md table, test annotations and explicit test.ps1 selection. Dynamic TestCaseSource requires an explicit native inventory and is not assigned an inferred count. Global qualifiers cannot bypass SDK or test ownership; ProjectReference uses the canonical owner path rather than a matching filename alone.

ARTIFACT-SNAPSHOT checks both versioned HTML files, publication identity/hash, tested revisions, the retained native method and rendering receipts. Changing HTML without new qualification is rejected by its hash. DOC-LINK refuses project escapes, and TEST-INVENTORY returns repair hints for duplicated selections.

## Rendering and publication contracts

ARTIFACT-SNAPSHOT binds the original publication, explicit report name, native verdict, exact HTML and geometry profile. RENDER-READABILITY requires distinct 1440/1100 px receipts, a visible navigator, four comparisons, functioning disclosures and zero table overflow or clipped cells. Negative controls independently corrupt each dimension and require constructive hints.

REPORT-EVIDENCE independently inspects comparison meaning and ordered action cells. Negative controls keep passing badges while corrupting expectations, routes, identity, completion, sequence, target or duration. Each contradiction must produce an owned repair hint. The browser auditor and snapshot admission use the same pure semantic rules.
