# RAG and evidence review

## At a glance

Use retrieval to find exact source excerpts and governance to check the original evidence for a claim. The operator reads both when deciding what to publish.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Sources["Sources"] -->|retrieve| Cite["Citations"] -->|inform| Review["Review"]
    Proof["Native evidence"] -->|validate| Verdict["Verdict"] -->|informs| Review
    Review -->|supports| Human["Human decision"]
```

<details>
<summary><strong>Legend — evidence and authority</strong></summary>

- Citations preserve the path, SHA-256, inclusive lines and original excerpt. Lexical matching helps locate relevant material.
- The native runner supplies the outcome. The evidence verifier checks that the original proof belongs to the selected run.
- The operator checks meaning and presentation before publication.

</details>

<details>
<summary><strong>References — source, review and publication</strong></summary>

- [Source retrieval](../atf-rag/README.md)
- [Evidence governance](Governance.md)
- [Report catalog](../artifacts/README.md)

</details>

## Review stages

| Stage | What to use | Result |
|---|---|---|
| Retrieve | A focused question and the public source inventory | Exact UTF-8 citations |
| Select | The named Shop case and the expected provider | A precise scope for the review |
| Verify | The original Extent, audit and TRX from one run | A verdict for the named method, engine and owned observations |
| Compare | The admitted evidence from Playwright and Selenium | Ordered business comparisons across providers |
| Review | The original report and the review verdict | An operator decision about publication |

<details>
<summary><strong>What counts as evidence</strong></summary>

- Match the original HTML, audit and TRX to the engine and named method. Read the actual TRX invocations alongside their counters.
- Use selection admission for a scoped TRX and the configured report directory. Use run verification when supplying the complete report directory explicitly.
- Match `UI_ONLY` and UI/API evidence to their own cases. Each selected case supplies its own observations and comparisons.
- Compare Playwright and Selenium as separate original runs. Review presentation in the original Extent report.
- Store auxiliary proof outside the checkout. The report catalog owns the retained HTML.

</details>

For a review score, record the verdict, rationale and limits beside its citations. Recheck the file bytes and line ranges before using a citation from an earlier review.

[Active feedback](feedback/README.md)

## Run the checks you need

Choose the row that owns the changed behavior. Review a protected test change against its exact Git base and original native evidence.

[Test-change register](governance/ATF_Test_Changes_Baseline.md)

| Review need | Native selector | Test source |
|---|---|---|
| Change retrieval, scope or citation ranges | `SourceRetrievalTests` | [Source](../atf-rag/src/test/SourceRetrievalTests.cs) |
| Change TRX admission, engine identity or comparisons | `NativeRunEvidenceTests` | [Source](../atf-governance/src/test/NativeRunEvidenceTests.cs) |
| Change this guide, its links or diagrams | `ProjectGovernanceTests` | [Source](../atf-governance/src/test/ProjectGovernanceTests.cs) |

<details>
<summary><strong>Native test selections</strong></summary>

```powershell
./build.ps1 -Locked

# Retrieval
dotnet test atf-rag/src/test/Atf.Rag.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName~Atf.Rag.Checks.SourceRetrievalTests'

# Evidence
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName~Atf.Governance.Checks.NativeRunEvidenceTests'

# Documentation
dotnet test atf-governance/src/test/Atf.Governance.Checks.csproj -c Release --no-build --no-restore --filter 'FullyQualifiedName=Atf.Governance.Checks.ProjectGovernanceTests.DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes'
```

</details>

## Read-only commands

<details>
<summary><strong>Retrieve context and review existing evidence</strong></summary>

Run from the repository root. Replace the evidence placeholders with explicit paths to existing files or directories. Save review output outside the checkout.

```powershell
./build.ps1 -Locked
dotnet run --project atf-governance/src/main -c Release --no-build -- --retrieve 'order evidence'
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-run playwright '<playwright-reports>' '<playwright-trx>'
dotnet run --project atf-governance/src/main -c Release --no-build -- --verify-selection playwright '<playwright-trx>'
dotnet run --project atf-governance/src/main -c Release --no-build -- --compare-runs '<playwright-reports>' '<playwright-trx>' '<selenium-reports>' '<selenium-trx>'
```

</details>

## Optional LangGraph pilot

A pilot can run alongside the current workflow to compare decisions on the same saved inputs. Use deterministic nodes for input validation, citations and native verification. Route the result to human review.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Inputs["Pinned inputs"] -->|retrieve| Cite["Citations"] -->|feed| Verify["Native check"]
    Verify -->|pass| Human["Human review"]
    Verify -->|refuse| Stop["Refusal"]
```

<details>
<summary><strong>Legend — pilot checkpoint</strong></summary>

- Record the bundle reference, commit, selection, policy digest and evidence hashes.
- Save a run ID and stage results in an external checkpoint. Revalidate input hashes before resuming.
- Route missing proof, changed inputs or native refusal to review. A passing result supplies evidence for the operator.

</details>

<details>
<summary><strong>References — pilot patterns</strong></summary>

- [LangGraph graph and routing](https://docs.langchain.com/oss/python/langgraph/graph-api)
- [LangGraph checkpoints](https://docs.langchain.com/oss/python/langgraph/persistence)

</details>

<details>
<summary><strong>Pilot acceptance cases</strong></summary>

| Scenario | Expected observation |
|---|---|
| Original inputs | Route and verdict match the native review |
| Changed evidence or source | Resume stops and identifies the changed input |
| Interrupted stage | Completed receipts are reused after validation. A retried stage produces one logical result |

Retain the comparison receipt with the external evidence before considering the pilot for routine use.

</details>
