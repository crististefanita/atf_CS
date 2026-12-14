# Artifact ownership and retention

## At a glance

Evidence has a producing run, a tested source revision and an acceptance boundary.
Generated output and selected versioned snapshots have different lifecycles.

## When does generated output become accepted?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Run["Execution"] -->|produces| Evidence["Run evidence"] -->|qualifies| Review["Acceptance gate"] -->|selects| Snapshot["Accepted snapshot"]
```

<details>
<summary><strong>Legend — execution is not automatic acceptance</strong></summary>

- A run produces native and report evidence.
- Qualification compares outcomes, artifact meaning and rendering; only the selected passing scope becomes an accepted snapshot.
- An HTML file alone is not acceptance.

</details>

<details>
<summary>References</summary>

- [Evidence catalog](reports/README.md)
- [Test strategy](../docs/Testing.md)

</details>

| Directory | Contents | Retention |
|---|---|---|
| test-results | Module TRX, nested NUnit XML and process controls | Generated; preserve selected qualification externally |
| test-results/governance/ | TRX from selected governance checks | Outside the public catalog; use one directory per run |
| runs | Per-run Extent HTML with inline screenshots | Generated; unique run directory |
| reports/current | Optional selected exports per engine | Generated; refresh only after qualification |
| reports/accepted | Two governed snapshots and adjacent receipts | Versioned; older selections recoverable from Git |

## Preserve useful proof

- Each run receives a unique directory, preserving its original native results.
- Keep rendered checkpoint views and receipts beside the selected qualification dossier.
- Commit only qualified extent-report.html files and their governed native/render receipts.
- Preserve source revision and exact hashes when refreshing a selected snapshot.

The [report catalog](reports/README.md), [test strategy](../docs/Testing.md) and
[reporting semantics](../docs/Reporting.md) identify the producing and accepting owners.

The [shared report storage check](../.github/workflows/report-artifacts.yml) verifies the destinations in the [project profile](../config/atf-report-artifacts.json).
