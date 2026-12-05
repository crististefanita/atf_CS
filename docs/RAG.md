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
| Change graph routing, checkpoint or native parity | `node --test pilot.test.mjs` | [Source](../atf-rag/pilot/pilot.test.mjs) |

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

<a id="langgraph-review"></a>

## LangGraph pilot

The opt-in pilot pauses after native retrieval and resumes in a new process. It verifies the original evidence with the project's own command and queues a passing result for human review.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Inputs["Pinned inputs"] -->|retrieve| Cite["Native citations"]
    Cite -->|saves| State["Checkpoint"]
    State -->|resumes| Verify["Native check"]
    Verify -->|pass| Human["Human review"]
    Verify -->|refuse| Stop["Refusal"]
```

<details>
<summary><strong>Legend — checkpoint and disposition</strong></summary>

- The checkpoint binds the commit, selection, policy, evidence and prepared runner. It keeps citation paths, digests and line ranges.
- Resume verifies the same inputs before any native check. A changed input produces a refusal and leaves the checkpoint intact.
- An accepted native verdict becomes `HUMAN_REVIEW`. A native evidence refusal stays `NATIVE_REFUSAL`.
- CS uses `--verify-run`. The verdict is scoped to the named provider, Extent, audit and native TRX.

</details>

<details>
<summary><strong>References — implementation and checkpoint pattern</strong></summary>

- [Pilot implementation](../atf-rag/pilot/pilot.mjs)
- [Component and native replay checks](../atf-rag/pilot/pilot.test.mjs)
- [LangGraph](https://docs.langchain.com/oss/javascript/langgraph/persistence)

</details>

<details>
<summary><strong>Pilot acceptance cases</strong></summary>

| Scenario | Expected observation |
|---|---|
| Original evidence | The graph and the native command agree on the verdict and exit status |
| Evidence changed after pause | Resume exits with `PILOT-INPUT-CHANGED` before native verification |
| Interrupted process | A new process reuses the saved citations. A completed retry returns the saved result |

</details>

<details>
<summary><strong>Prepare the runtime, run component checks, then pause and resume</strong></summary>

Install and run the pilot with Node.js 22 or later. Run the commands from a clean Git checkout. Use a fresh external directory for the copied pilot, the checkpoint and its result. Keep the original evidence separate.

```powershell
$runDir = (Resolve-Path '<existing-external-work-directory>').Path
$pilot = Join-Path $runDir 'pilot'
Copy-Item 'atf-rag/pilot' -Destination $pilot -Recurse
npm --prefix $pilot ci --ignore-scripts
npm --prefix $pilot test

$checkpoint = Join-Path $runDir 'review.checkpoint.json'
./build.ps1 -Locked
$runtime = (Get-Command dotnet).Source
$assembly = 'atf-governance/src/main/bin/Release/net10.0/Atf.Governance.dll'
$inputs = @('--runtime', $runtime, '--assembly', $assembly, '--engine', 'playwright', '--evidence', '<original-report-directory>', '--trx', '<original-trx>', '--query', 'order total browser api')
node "$pilot/pilot.mjs" pause --checkpoint $checkpoint @inputs
node "$pilot/pilot.mjs" resume --checkpoint $checkpoint @inputs
```

</details>

<details>
<summary><strong>Replay against original native evidence</strong></summary>

Set `ATF_PILOT_NATIVE_CASE` to a JSON descriptor in the external review directory. Run the same component command with this variable set to add the cross-process native comparison.

- `root`, `runtime` and `nativeArgs` identify the checkout and direct native verification command.
- `pilotArgs` holds the same review inputs. `expectedExitCode` records the native expectation.
- `checkpoint` and `changedCheckpoint` name unused files. `changedFile` is the relative path of an original file to alter in a test-owned copy.

</details>
