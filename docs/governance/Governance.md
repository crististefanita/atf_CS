# Constructive governance

A finding points to an owner, a source line or artifact contract, and a repair.

| Check | Expected result |
|---|---|
| Negative control | Fails for the intended defect |
| Repaired example | Passes under the same rule |

## How do we treat a finding?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Owned source"] -->|supports| Contract["Declared contract"] -->|rejects drift| Finding["Repair hint"] -->|recheck| Repair["Restored example"]
```

<details>
<summary><strong>Legend — source, contract and repair</strong></summary>

- Live declarations support the documented contract.
- A bounded check rejects drift and gives an owned repair hint.
- Rechecking the repaired example closes that specific gap; it does not prove every semantic or visual property.

</details>

<details>
<summary>References</summary>

- [atf-governance](../../atf-governance/README.md)
- [Documentation policy](Documentation.md)

</details>

- Fix the document, declaration or evidence named by the finding.
- Preserve the original failed control and demonstrate the repaired case.
- Reconcile the criterion in feedback after native and paired-edition checks.

The [documentation standard](Documentation.md) owns readable composition. [README rules](../../atf-governance/src/main/Documentation/ReadmeRules.cs) protect selected inventories; The [CS Markdown profile](../../atf-governance/src/main/Documentation/DocumentationRules.cs) checks orientation and sentence budgets.

The [shared bridge](../../atf-governance/src/main/Documentation/SharedMarkdownLinks.cs) applies the library rules for structure, diagrams and links.

The NUnit selection also applies the J0 limit of eight C# files per directory. Markdown groups require an index and at most eight immediate entries.

| Owner | Scope | Native proof |
|---|---|---|
| Published Governance Kit | Markdown navigation and protected test changes | Verify routes, exact Git scope and the bound native results |
| Atf.Governance | Roslyn ownership, solution graph and test selection | Reject escaping project references and missing local owners |
| Shop checks | Selected application cases and both providers | Discover the same six identities through one fixture |
| Edition audit | EN/RO document structure and shared source bytes | Audit the two edition roots after a locked build |

<details>
<summary><strong>Rule catalogue and constructive remediation</strong></summary>

| Rule | Rejected condition | Repair direction |
|---|---|---|
| SDK-OWNER / PROJECT-EDGE | Provider SDK or dependency in the wrong owner | Use the neutral UI contract |
| MODULE-LAYOUT | Source or project outside its root module | Use the owner’s `src/main` or `src/test` lane |
| BUILD-POLICY | Duplicate root files or drifting build and restore settings | Use the shared properties and standard SDK import order |
| NAMESPACE-PATH / TEST-SCOPE | Namespace drift or tests in production | Restore module/source ownership |
| CODE-ENGLISH / GENERIC-NAME | Localized code or numbered framework identity | English identifiers/comments; reusable names |
| LIBRARY-ORIGIN | Physical or loaded publication differs | Restore the original pair |
| DOC-README-SHAPE / ORIENTATION / FACTS | Missing, hidden or misplaced orientation | Visible purpose, boundary and verification |
| DOC-README-STACK / ANCHOR / TABLE | Open or malformed selected inventory | Closed disclosure and stable owner anchors |
| DOC-TECHNOLOGY | Missing/stale selection or wrong scope | Follow physical declarations |
| DOC-DIRECTION / DIAGRAM-SIZE / LABEL / EDGE | Oversized or unexplained flow | Compact horizontal concepts with named relationships |
| DOC-DIAGRAM-STYLE / DOC-LEGEND-BULLETS | Layout profile or readable legend is missing | Use the documented compact init and two to five direct legend bullets |
| DOC-LEGEND | Legend borrowed from a later section | Immediate closed legend for that diagram |
| DOC-PROSE / PROSE-RUN | Wrapped dense prose or repeated paragraphs | Bullets, compact tables or explained diagrams |
| DOC-TABLE / STYLE | Malformed table or injected presentation | Semantic Markdown and bounded cells |
| DOC-COMMAND / FENCE / DISCLOSURE | Visible recipes or malformed blocks | Closed operational details and typed fences |
| DOC-LINK | Missing or machine-specific route | Relative maintained owner link |
| EDITION-STRUCTURE / LANGUAGE / CODE | Missing sections, changed code or untranslated prose | Paired hierarchy, disclosures, links and shared bytes |
| TEST-INVENTORY | Source, script and visible counts disagree | Reconcile the actual selected lane |
| TEST-CHANGE / TEST-PROOF | Protected path lacks a current control or original receipt | Follow the [test-change register](ATF_Test_Changes_Baseline.md) |
| ARTIFACT-SNAPSHOT / RENDER-READABILITY | Changed snapshot or invalid render receipt | Requalify exact bytes and geometry |
| REPORT-EVIDENCE | Passing badges contradict observed values/actions | Restore actual comparison and ordering meaning |

</details>

## What the gates establish

| Gate | Establishes | Remains separate |
|---|---|---|
| Source/component checks | Declared ownership, controlled refusals and repaired behavior | Complete MSBuild/language proof |
| Paired-edition CLI | Same paths/bytes, code blocks, links and document hierarchy | Full natural-language translation quality |
| Artifact admission | Exact native/render receipts and retained source semantics | A new application run |
| Current Shop run | Engine, original HTML digest, six native outcomes and required UI/API comparisons | Visual inspection |
| Provider parity | Same ordered actions, named expectations and HTTP route shapes | Per-run IDs, timings and screenshots |
| Reader inspection | Observed layout, wrapping and useful diagrams | A universal browser or business guarantee |

- Roslyn distinguishes SDK references from strings in test data.
- Markdown checks inspect complete paragraphs, both fence styles and each diagram’s immediate legend.
- The verified Java bridge gives Markdown two minutes and Git test-change review six minutes, with individual Git operations bounded by the kit.
- The [test-change register](ATF_Test_Changes_Baseline.md) records reviewed Git deltas and their native proof.

<details>
<summary><strong>Audit both actual editions after the locked build</strong></summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --audit-editions <english-root> <romanian-root>
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-run playwright <report-directory> <Application.trx>
dotnet run --project atf-governance/src/main -c Release --no-build -- --compare-runs <playwright-report-directory> <playwright-trx> <selenium-report-directory> <selenium-trx>
```

</details>

## Evidence is owned, not inferred

- Test selection follows annotations, the runner script and the visible testing table.
- Artifact admission binds exact HTML, original publication, tested revision and receipts.
- Current-run verification matches audit cases to the original application TRX.
- Semantic rules require original HTTP comparisons for three cases and preserve UI-only scope for the others.
- The provider check compares ordered audit entries from independently qualified originals.
- Disclosure interaction and 1440/1100 px geometry belong to a separate render receipt.

The [test change register](ATF_Test_Changes_Baseline.md) links local controls to native evidence.
