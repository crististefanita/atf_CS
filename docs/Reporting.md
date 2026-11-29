# Original Java reporting, auditable .NET observations

The consumer computes business comparisons and retains complete expected/actual
values. The exact published Java JAR owns HTML, CSS, interaction and redaction.
C# has no parallel Extent renderer. [Provenance](../lib/README.md) binds the bytes.

```mermaid
flowchart LR
    Actions["Completed mechanics"] --> Checkpoint["Next UI checkpoint"]
    Observation["Captured state"] --> Comparison["Independent expected / actual"]
    Comparison --> Checkpoint
    Checkpoint --> Transport["Strict JSON-lines"]
    Transport --> Java["Original Java Reporting"]
    Java --> HTML["Extent + artifact inspection"]
```

<details>
<summary>Legend — comparison and presentation owners</summary>

Mechanics attach once to the next validation and are cleared. Comparison verdicts come from C# observations. The Java adapter maps them to published API values and authors the phase inventory used by the original artifact inspector.

</details>

## Read the report

| Surface | Meaning | Acceptance boundary |
|---|---|---|
| SETUP | Browser acquisition | Failure prevents the body |
| TEST BODY | Operations and business checkpoints | Four independent comparisons in the retained example |
| Actions | Completed mechanics preceding this checkpoint | Collapsed; attached once |
| Assert | Name, expected, actual and result | A failed comparison cannot become PASS |
| Screenshot | Complete configured viewport PNG | Context, not an independent verdict |
| TEARDOWN | Resource release | Failure cannot hide the body result |

The published 240-character preview remains unchanged. Neutral C# values and
transport retain complete text. Java phase timing includes process publication;
per-action elapsed time is observed in C#. Cross-runtime wall-clock timings are
not claimed identical to the Java source framework.

## Transport and failure ownership

One owned Java process serves one report run. Versioned request IDs, serialized
operations and acknowledgements protect ordering. Startup checks the actually
loaded publication hash against the original manifest. Each request has a 120-second
deadline; disposal closes stdin and bounds process release.

Malformed operations and out-of-order calls are rejected. Missing comparisons,
unfinished invocations and cleanup-only failures reject success. A transport failure
fails the native invocation. UI steps never manufacture HTTP evidence.

JVM classpath arguments are relative to the captured working directory. Full paths and Unicode values travel through UTF-8 JSON; the component control starts the publication from a relocated Unicode root.

IReportCase is the publication boundary consumed by the NUnit adapter. Its failure is retained without preventing browser release. Component controls decorate the actual Java report to reject a diagnostic or cleanup-phase transition; they do not introduce another renderer.

## Cross-process session integrity

The default 120-second budget starts before waiting for channel ownership and covers admission plus I/O. Cancellation before dispatch consumes no frame. Cancellation after dispatch, EOF or a malformed acknowledgement faults the session; later calls receive the original cause and require a new run. A correlated operation refusal remains recoverable.

Disposal blocks new requests and cancels in-flight I/O. Concurrent disposal callers await the same release. The owned process has 15 seconds for graceful release, followed by at most 5 seconds to confirm forced termination. These budgets cover admission and I/O, not serialization CPU time.

The [ReadLineAsync contract](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader.readlineasync?view=net-10.0) allows partial buffered data to be lost on cancellation; an interrupted dispatched request therefore makes the channel unusable. [Process termination](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.kill?view=net-10.0) is explicitly awaited because Kill is asynchronous.
