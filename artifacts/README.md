# Artifact ownership and retention

Generated evidence stays outside production source. Each execution receives a
unique directory; a later run does not overwrite original native results.

| Directory | Evidence | Retention |
|---|---|---|
| test-results | Original per-module TRX, inner NUnit XML and process logs | Preserve selected acceptance; disposable build controls are ignored |
| runs | Original Java Extent HTML with inline screenshots | One directory per run |
| reports/current | Selected accepted report per engine | Replace only after qualification; preserve the previous selection externally |

[Report catalog](reports/README.md), [testing strategy](../docs/Testing.md) and
[reporting semantics](../docs/Reporting.md) explain ownership. No generated HTML is
claimed accepted solely because it exists; native outcomes and artifact inspection
must agree.

The reports/accepted directory is versioned: it retains only the qualified selection for each engine and its adjacent evidence. The runs, test-results and reports/current directories remain regenerable output. Prior accepted snapshots remain recoverable in Git history.

Offline rendering receipts and checkpoint views belong to their selected acceptance dossier. They prove report behavior separately from the application verdict. Commit only the accepted extent-report.html and its governed native/render receipts.
