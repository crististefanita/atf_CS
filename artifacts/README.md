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
